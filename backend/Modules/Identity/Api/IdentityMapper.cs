using api_rest.Modules.Identity.Domain;

namespace api_rest.Modules.Identity.Api;

public static class IdentityMapper
{
    public static User ToModel(AuthUserResource resource)
    {
        return new User
        {
            Login = resource.Login,
            Password = resource.Password
        };
    }
}
