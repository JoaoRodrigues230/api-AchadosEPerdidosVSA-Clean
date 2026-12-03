using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_AchadosEPerdidos.Features.Locais.ListarLocais;
using API_AchadosEPerdidos.Features.Locais.SalvarLocal;

namespace API_AchadosEPerdidos.Features.Locais;

[ApiController]
[Route("locais")]
public class LocalController : ControllerBase
{
    private readonly IMediator _mediator;

    public LocalController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObterLocais()
    {
        var resultado = await _mediator.Send(new ListarLocaisQuery());
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPost]
    public async Task<IActionResult> CriarLocal([FromBody] SalvarLocalRequest request)
    {
        var resultado = await _mediator.Send(new CriarLocalCommand(request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarLocal([FromRoute] int id, [FromBody] SalvarLocalRequest request)
    {
        var resultado = await _mediator.Send(new AtualizarLocalCommand(id, request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }
}
