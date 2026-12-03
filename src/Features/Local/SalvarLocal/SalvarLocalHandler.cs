using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using API_AchadosEPerdidos.Features.Locais.ListarLocais;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LocalModel = API_AchadosEPerdidos.Features.Local.Models.Local;

namespace API_AchadosEPerdidos.Features.Locais.SalvarLocal;

public record SalvarLocalRequest(string Nome);
public record CriarLocalCommand(SalvarLocalRequest Request) : IRequest<IResult>;
public record AtualizarLocalCommand(int Id, SalvarLocalRequest Request) : IRequest<IResult>;

public class CriarLocalHandler : IRequestHandler<CriarLocalCommand, IResult>
{
    private readonly AppDbContext _context;
    public CriarLocalHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(CriarLocalCommand command, CancellationToken ct)
    {
        var nome = command.Request.Nome?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome do local é obrigatório." });

        var existe = await _context.Locais.AnyAsync(l => l.Nome.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe um local com esse nome." });

        var local = new LocalModel { Nome = nome };
        _context.Locais.Add(local);
        await _context.SaveChangesAsync(ct);

        return Results.Created($"/locais/{local.Id}", new LocalDto(local.Id, local.Nome));
    }
}

public class AtualizarLocalHandler : IRequestHandler<AtualizarLocalCommand, IResult>
{
    private readonly AppDbContext _context;
    public AtualizarLocalHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(AtualizarLocalCommand command, CancellationToken ct)
    {
        var nome = command.Request.Nome?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome do local é obrigatório." });

        var local = await _context.Locais.FirstOrDefaultAsync(l => l.Id == command.Id, ct);
        if (local == null)
            return Results.NotFound(new { mensagem = "Local não encontrado." });

        var existe = await _context.Locais.AnyAsync(l => l.Id != command.Id && l.Nome.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe um local com esse nome." });

        local.Nome = nome;
        await _context.SaveChangesAsync(ct);

        return Results.Ok(new LocalDto(local.Id, local.Nome));
    }
}
