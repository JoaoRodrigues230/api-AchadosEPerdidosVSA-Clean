using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using API_AchadosEPerdidos.Features.Categorias.ListarCategorias;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using CategoriaModel = API_AchadosEPerdidos.Features.Itens.Models.Categoria;

namespace API_AchadosEPerdidos.Features.Categorias.SalvarCategoria;

public record SalvarCategoriaRequest(string Nome);
public record CriarCategoriaCommand(SalvarCategoriaRequest Request) : IRequest<IResult>;
public record AtualizarCategoriaCommand(int Id, SalvarCategoriaRequest Request) : IRequest<IResult>;

public class CriarCategoriaHandler : IRequestHandler<CriarCategoriaCommand, IResult>
{
    private readonly AppDbContext _context;
    public CriarCategoriaHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(CriarCategoriaCommand command, CancellationToken ct)
    {
        var nome = command.Request.Nome?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome da categoria é obrigatório." });

        var existe = await _context.Categorias.AnyAsync(c => c.Nome.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe uma categoria com esse nome." });

        var categoria = new CategoriaModel { Nome = nome };
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync(ct);

        return Results.Created($"/categorias/{categoria.Id}", new CategoriaDto(categoria.Id, categoria.Nome));
    }
}

public class AtualizarCategoriaHandler : IRequestHandler<AtualizarCategoriaCommand, IResult>
{
    private readonly AppDbContext _context;
    public AtualizarCategoriaHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(AtualizarCategoriaCommand command, CancellationToken ct)
    {
        var nome = command.Request.Nome?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome da categoria é obrigatório." });

        var categoria = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == command.Id, ct);
        if (categoria == null)
            return Results.NotFound(new { mensagem = "Categoria não encontrada." });

        var existe = await _context.Categorias.AnyAsync(c => c.Id != command.Id && c.Nome.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe uma categoria com esse nome." });

        categoria.Nome = nome;
        await _context.SaveChangesAsync(ct);

        return Results.Ok(new CategoriaDto(categoria.Id, categoria.Nome));
    }
}
