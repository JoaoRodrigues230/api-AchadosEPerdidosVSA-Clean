using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_AchadosEPerdidos.Features.Status.ListarStatus;
using API_AchadosEPerdidos.Features.Status.SalvarStatus;

namespace API_AchadosEPerdidos.Features.Status;

[ApiController]
[Route("status")]
public class StatusController : ControllerBase
{
    private readonly IMediator _mediator;

    public StatusController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObterStatus()
    {
        var resultado = await _mediator.Send(new ListarStatusQuery());
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPost]
    public async Task<IActionResult> CriarStatus([FromBody] SalvarStatusRequest request)
    {
        var resultado = await _mediator.Send(new CriarStatusCommand(request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarStatus([FromRoute] int id, [FromBody] SalvarStatusRequest request)
    {
        var resultado = await _mediator.Send(new AtualizarStatusCommand(id, request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }
}
