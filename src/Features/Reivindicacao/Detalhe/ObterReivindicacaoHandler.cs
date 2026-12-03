using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace API_AchadosEPerdidos.Features.Reivindicacao.Detalhe;

public record ReivindicacaoItemDto(
    int Id,
    string Nome,
    string? Descricao,
    string? InfoAdicional,
    DateTime DataAchado,
    int CategoriaId,
    string CategoriaNome,
    int LocalId,
    string LocalNome,
    int StatusId,
    string StatusNome,
    string? FotoCapaUrl,
    List<string> ImagensUrl
);

public record ReivindicacaoUsuarioDto(
    Guid Id,
    string Nome,
    string Email,
    string Telefone
);

public record ReivindicacaoDetalheDto(
    int ReivindicacaoId,
    DateTime DataSolicitacao,
    string ProvaEscrita,
    int StatusId,
    string StatusNome,
    string? MotivoReprovacao,
    DateTime? DataAnalise,
    ReivindicacaoItemDto? Item,
    ReivindicacaoUsuarioDto? Solicitante,
    ReivindicacaoUsuarioDto? Analista
);

public record ObterReivindicacaoPorIdQuery(int Id) : IRequest<IResult>;

public class ObterReivindicacaoPorIdHandler : IRequestHandler<ObterReivindicacaoPorIdQuery, IResult>
{
    private readonly AppDbContext _context;
    public ObterReivindicacaoPorIdHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(ObterReivindicacaoPorIdQuery request, CancellationToken ct)
    {
        var reivindicacao = await _context.Reivindicacoes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (reivindicacao == null)
            return Results.NotFound(new { mensagem = "Reivindicação não encontrada." });

        var item = await _context.Itens
            .Include(i => i.Categoria)
            .Include(i => i.Local)
            .Include(i => i.StatusItem)
            .Include(i => i.Imagens)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == reivindicacao.ItemId, ct);

        var idsUsuarios = new List<Guid> { reivindicacao.UsuarioId };
        if (reivindicacao.UsuarioAnaliseId.HasValue)
            idsUsuarios.Add(reivindicacao.UsuarioAnaliseId.Value);

        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Where(u => idsUsuarios.Contains(u.Id))
            .Select(u => new ReivindicacaoUsuarioDto(u.Id, u.Nome, u.Email, u.Telefone))
            .ToListAsync(ct);

        var statusNome = await _context.StatusItens
            .AsNoTracking()
            .Where(s => s.Id == reivindicacao.StatusId)
            .Select(s => s.Status)
            .FirstOrDefaultAsync(ct);

        ReivindicacaoItemDto? itemDto = null;
        if (item != null)
        {
            var capa = item.Imagens.FirstOrDefault(img => img.IsMain) ?? item.Imagens.FirstOrDefault();
            itemDto = new ReivindicacaoItemDto(
                item.Id,
                item.Nome,
                item.Descricao,
                item.InfoAdd,
                item.DataAchado,
                item.CategoriaId,
                item.Categoria != null ? item.Categoria.Nome : "Sem Categoria",
                item.LocalId,
                item.Local != null ? item.Local.Nome : "Sem Local",
                item.StatusId,
                item.StatusItem != null ? item.StatusItem.Status : "Sem Status",
                capa?.Url,
                item.Imagens.Select(img => img.Url).ToList()
            );
        }

        var dto = new ReivindicacaoDetalheDto(
            reivindicacao.Id,
            reivindicacao.DataSolicitacao,
            reivindicacao.Prova,
            reivindicacao.StatusId,
            statusNome ?? "Sem Status",
            reivindicacao.MotivoReprovacao,
            reivindicacao.DataAnalise,
            itemDto,
            usuarios.FirstOrDefault(u => u.Id == reivindicacao.UsuarioId),
            reivindicacao.UsuarioAnaliseId.HasValue
                ? usuarios.FirstOrDefault(u => u.Id == reivindicacao.UsuarioAnaliseId.Value)
                : null
        );

        return Results.Ok(dto);
    }
}
