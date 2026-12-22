using api_rest.Infrastructure.Api;
using api_rest.Modules.Identity.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api_rest.Modules.Identity.Api;

[Route("api/[controller]")]
[AllowAnonymous]
[ApiController]
[Produces("application/json")]
public class AuthenticationController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IConfiguration _configuration;

    public AuthenticationController(IUserService userService, IConfiguration configuration)
    {
        _userService = userService;
        _configuration = configuration;
    }

    /// <summary>
    /// Autentica um usuário e retorna um token JWT
    /// </summary>
    /// <param name="resource">Credenciais do usuário (login e senha)</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Token JWT com prefixo Bearer se as credenciais forem válidas</returns>
    /// <response code="200">Login realizado com sucesso, retorna o token JWT completo com 'Bearer' prefix</response>
    /// <response code="400">Credenciais inválidas ou erro na validação</response>
    /// <remarks>
    /// O token retornado já inclui o prefixo "Bearer" e pode ser copiado diretamente para o campo Authorization.
    /// 
    /// Exemplo de uso:
    /// 1. Copie o token completo retornado no campo "token"
    /// 2. Cole diretamente no campo Authorization dos outros endpoints
    /// 3. O token expira em 30 minutos
    /// </remarks>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> VerifyLogin(
        [FromBody] AuthUserResource resource,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var user = IdentityMapper.ToModel(resource);
        var result = await _userService.FirstOrDefaultAsync(
            user.Login,
            user.Password,
            cancellationToken);

        if (result == null)
            return Unauthorized(new
            {
                error = true,
                message = "Login ou senha inválidos."
            });

        var token = CryptoFunctions.GenerateToken(_configuration, result);

        return Ok(new
        {
            error = false,
            result = new
            {
                token = $"Bearer {token}",
                tokenType = "Bearer",
                expiresIn = 30 * 60,
                user = new { result.Id, result.Login }
            }
        });
    }
}
