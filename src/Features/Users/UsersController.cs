using MediatR;
using Microsoft.AspNetCore.Mvc;
using API_AchadosEPerdidos.Features.Users.CreateUser;
using API_AchadosEPerdidos.Features.Users.Login;
using API_AchadosEPerdidos.Features.Users.ConfirmUser;
using API_AchadosEPerdidos.Features.Users.ListarUsuarios;
using API_AchadosEPerdidos.Features.Users.AtualizarUsuario;

namespace API_AchadosEPerdidos.Features.Users;

[ApiController]
[Route("usuario")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> CriarUsuario(CreateUserRequest request)
    {
        var userId = await _mediator.Send(new CreateUserCommand(request));
        return Ok(new { id = userId, message = "Usuário cadastrado com sucesso!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var response = await _mediator.Send(new LoginCommand(request));

        if (response == null)
            return Unauthorized(new { message = "E-mail ou senha inválidos." });
        return Ok(response);
    }

    [HttpGet("confirm")]
    public async Task<IActionResult> ConfirmarEmail([FromQuery] Guid token)
    {
        var result = await _mediator.Send(new ConfirmUserCommand(token));
        return result ? Ok("Conta confirmada com sucesso!") : BadRequest("Token inválido ou expirado.");
    }

    [HttpGet]
    public async Task<IActionResult> ListarUsuarios()
    {
        var resultado = await _mediator.Send(new ListarUsuariosQuery());
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> AtualizarUsuario([FromRoute] Guid id, [FromBody] AtualizarUsuarioRequest request)
    {
        var resultado = await _mediator.Send(new AtualizarUsuarioCommand(id, request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }
}
