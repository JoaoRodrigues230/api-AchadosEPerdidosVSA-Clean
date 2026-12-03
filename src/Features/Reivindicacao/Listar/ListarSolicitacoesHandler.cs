using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace API_AchadosEPerdidos.Features.Reivindicacao.ObterPendentes;

public record SolicitacaoPendenteDto(
    int ReivindicacaoId,
    int ItemId,
    string ItemNome,
    string CategoriaNome,
    string LocalNome,
    string? FotoCapaUrl,
    Guid AlunoId,
    string SolicitanteNome,
    string SolicitanteEmail,
    string SolicitanteTelefone,
    DateTime DataSolicitacao,
    string ProvaEscrita,
    int StatusId,
    string StatusNome
);

public record ObterSolicitacoesPendentesQuery() : IRequest<IResult>;

public class ObterSolicitacoesPendentesHandler : IRequestHandler<ObterSolicitacoesPendentesQuery, IResult>
{
    private readonly AppDbContext _context;

    public ObterSolicitacoesPendentesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IResult> Handle(ObterSolicitacoesPendentesQuery request, CancellationToken ct)
    {
        var solicitacoes = await (
            from r in _context.Reivindicacoes.AsNoTracking()
            where r.StatusId == 7
            join i in _context.Itens on r.ItemId equals i.Id into itens
            from item in itens.DefaultIfEmpty()
            join u in _context.Usuarios on r.UsuarioId equals u.Id into usuarios
            from usuario in usuarios.DefaultIfEmpty()
            join s in _context.StatusItens on r.StatusId equals s.Id into status
            from st in status.DefaultIfEmpty()
            orderby r.DataSolicitacao
            select new SolicitacaoPendenteDto(
                r.Id,
                r.ItemId,
                item != null ? item.Nome : "Item Desconhecido",
                item != null && item.Categoria != null ? item.Categoria.Nome : "Sem Categoria",
                item != null && item.Local != null ? item.Local.Nome : "Sem Local",
                item != null
                    ? item.Imagens.OrderByDescending(img => img.IsMain).Select(img => img.Url).FirstOrDefault()
                    : null,
                r.UsuarioId,
                usuario != null ? usuario.Nome : "Usuário Desconhecido",
                usuario != null ? usuario.Email : "",
                usuario != null ? usuario.Telefone : "",
                r.DataSolicitacao,
                r.Prova,
                r.StatusId,
                st != null ? st.Status : "Sem Status"
            ))
            .ToListAsync(ct);

        return Results.Ok(solicitacoes);
    }
}
