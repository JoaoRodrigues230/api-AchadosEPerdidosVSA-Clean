using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using API_AchadosEPerdidos.Features.Categorias.ListarCategorias;
using API_AchadosEPerdidos.Features.Categorias.SalvarCategoria;

namespace API_AchadosEPerdidos.Features.Categorias;

[ApiController]
[Route("categorias")]
public class CategoriaController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ObterCategorias()
    {
        var resultado = await _mediator.Send(new ListarCategoriasQuery());
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPost]
    public async Task<IActionResult> CriarCategoria([FromBody] SalvarCategoriaRequest request)
    {
        var resultado = await _mediator.Send(new CriarCategoriaCommand(request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarCategoria([FromRoute] int id, [FromBody] SalvarCategoriaRequest request)
    {
        var resultado = await _mediator.Send(new AtualizarCategoriaCommand(id, request));
        await resultado.ExecuteAsync(HttpContext);
        return new EmptyResult();
    }
}
