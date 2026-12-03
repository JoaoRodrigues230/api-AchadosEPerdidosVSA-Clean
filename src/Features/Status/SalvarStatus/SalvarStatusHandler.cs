using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using API_AchadosEPerdidos.Features.Status.ListarStatus;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StatusItemModel = API_AchadosEPerdidos.Features.Itens.Models.StatusItem;

namespace API_AchadosEPerdidos.Features.Status.SalvarStatus;

public record SalvarStatusRequest(string StatusSet);
public record CriarStatusCommand(SalvarStatusRequest Request) : IRequest<IResult>;
public record AtualizarStatusCommand(int Id, SalvarStatusRequest Request) : IRequest<IResult>;

public class CriarStatusHandler : IRequestHandler<CriarStatusCommand, IResult>
{
    private readonly AppDbContext _context;
    public CriarStatusHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(CriarStatusCommand command, CancellationToken ct)
    {
        var nome = command.Request.StatusSet?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome do status é obrigatório." });

        var existe = await _context.StatusItens.AnyAsync(s => s.Status.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe um status com esse nome." });

        var status = new StatusItemModel { Status = nome };
        _context.StatusItens.Add(status);
        await _context.SaveChangesAsync(ct);

        return Results.Created($"/status/{status.Id}", new StatusDto(status.Id, status.Status));
    }
}

public class AtualizarStatusHandler : IRequestHandler<AtualizarStatusCommand, IResult>
{
    private readonly AppDbContext _context;
    public AtualizarStatusHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(AtualizarStatusCommand command, CancellationToken ct)
    {
        var nome = command.Request.StatusSet?.Trim();
        if (string.IsNullOrWhiteSpace(nome))
            return Results.BadRequest(new { mensagem = "O nome do status é obrigatório." });

        var status = await _context.StatusItens.FirstOrDefaultAsync(s => s.Id == command.Id, ct);
        if (status == null)
            return Results.NotFound(new { mensagem = "Status não encontrado." });

        var existe = await _context.StatusItens.AnyAsync(s => s.Id != command.Id && s.Status.ToLower() == nome.ToLower(), ct);
        if (existe)
            return Results.Conflict(new { mensagem = "Já existe um status com esse nome." });

        status.Status = nome;
        await _context.SaveChangesAsync(ct);

        return Results.Ok(new StatusDto(status.Id, status.Status));
    }
}
