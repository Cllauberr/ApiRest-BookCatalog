using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Library.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Library;

/// <summary>Arquivamento e bloqueio emergencial, sem apagar versões.</summary>
public sealed class AvailabilityService(TestalumeDbContext context, IAccessService access, TimeProvider time)
{
    public Task<AvailabilityResponse> ArchiveAsync(
        Guid resourceId, string justification, Actor actor, CancellationToken cancellationToken) =>
        MoveAsync(resourceId, Availability.Active, Availability.Archived, justification, actor, cancellationToken);

    public Task<AvailabilityResponse> RestoreAsync(
        Guid resourceId, string justification, Actor actor, CancellationToken cancellationToken) =>
        MoveAsync(resourceId, Availability.Archived, Availability.Active, justification, actor, cancellationToken);

    public async Task<AvailabilityResponse> BlockAsync(
        Guid resourceId, EmergencyRequest request, Actor actor, CancellationToken cancellationToken)
    {
        var resource = await FindAsync(resourceId, Permissions.ResourceEmergencyBlock, actor, cancellationToken);
        if (resource.Availability == Availability.EmergencyBlocked)
        {
            return new AvailabilityResponse(resource.Id, resource.Availability, time.GetUtcNow());
        }

        resource.AvailabilityBeforeBlock = resource.Availability;
        return await ChangeAsync(
            resource, Availability.EmergencyBlocked, request.Justification, request.IncidentReference, actor, cancellationToken);
    }

    public async Task<AvailabilityResponse> UnblockAsync(
        Guid resourceId, string incidentReference, Actor actor, CancellationToken cancellationToken)
    {
        var resource = await FindAsync(resourceId, Permissions.ResourceEmergencyBlock, actor, cancellationToken);
        if (resource.Availability != Availability.EmergencyBlocked)
        {
            throw ApiException.Conflict("The resource is not blocked.");
        }

        var previous = resource.AvailabilityBeforeBlock ?? Availability.Active;
        resource.AvailabilityBeforeBlock = null;
        return await ChangeAsync(resource, previous, "Emergency block removed.", incidentReference, actor, cancellationToken);
    }

    private async Task<AvailabilityResponse> MoveAsync(
        Guid resourceId, Availability from, Availability to, string justification, Actor actor,
        CancellationToken cancellationToken)
    {
        var resource = await FindAsync(resourceId, Permissions.ResourceArchive, actor, cancellationToken);
        return resource.Availability == from
            ? await ChangeAsync(resource, to, justification, null, actor, cancellationToken)
            : throw ApiException.Conflict($"The resource must be {from}.");
    }

    private async Task<CatalogResource> FindAsync(
        Guid resourceId, string permission, Actor actor, CancellationToken cancellationToken)
    {
        var resource = await context.Resources.SingleOrDefaultAsync(r => r.Id == resourceId, cancellationToken)
            ?? throw ApiException.NotFound();
        if ((await access.ScopeAsync(actor, permission, cancellationToken)).Allows(resource.ModuleKey))
        {
            return resource;
        }

        throw resource.IsPublic() ? ApiException.Forbidden() : ApiException.NotFound();
    }

    private async Task<AvailabilityResponse> ChangeAsync(
        CatalogResource resource, Availability to, string justification, string? incident, Actor actor,
        CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        context.AvailabilityEvents.Add(new AvailabilityEvent
        {
            ResourceId = resource.Id,
            ActorUserId = actor.Id,
            From = resource.Availability,
            To = to,
            Justification = justification,
            IncidentReference = incident,
            CreatedAt = now
        });
        resource.Availability = to;
        resource.Revision = Guid.NewGuid();
        await context.SaveChangesAsync(cancellationToken);
        return new AvailabilityResponse(resource.Id, to, now);
    }
}
