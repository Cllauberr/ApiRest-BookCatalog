using AutoMapper;
using api_rest.Util;
using api_rest.Resources;
using api_rest.Extensions;
using api_rest.Domain.Models;
using api_rest.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace api_rest.Controllers;

[Route("api/[controller]")]
[AllowAnonymous]
[ApiController]
[Produces("application/json")]
public class AuthenticationController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;

    public AuthenticationController(IUserService userService, IMapper mapper, IConfiguration configuration)
    {
        _userService = userService;
        _mapper = mapper;
        _configuration = configuration;
    }

    /// <summary>
    /// Autentica um usuário e retorna um token JWT
    /// </summary>
    /// <param name="resource">Credenciais do usuário (login e senha)</param>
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
    public async Task<ActionResult> VerifyLogin([FromBody] AuthUserResource resource)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState.GetErrorMessages());

            var user = _mapper.Map<AuthUserResource, User>(resource);
            var result = await _userService.FirstOrDefaultAsync(user.Login, user.Password);

            if (result == null)
                return BadRequest("!Aviso - Nome de usuário ou senha errado(s)!");

            var token = CryptoFunctions.GenerateToken(_configuration, result);

            return Ok(new
            {
                error = false,
                result = new
                {
                    token = $"Bearer {token}",
                    tokenType = "Bearer",
                    expiresIn = 30 * 60, // 30 minutos em segundos
                    user = new { result.Id, result.Login }
                }
            });
        }
        catch (Exception)
        {
            var message = "!Aviso - falha no login!";
            return BadRequest(new { error = true, result = new { message } });
        }
    }
}
