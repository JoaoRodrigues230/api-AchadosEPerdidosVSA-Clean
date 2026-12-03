using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace API_AchadosEPerdidos.Features.Users.ListarUsuarios;

public record UsuarioDto(
    Guid Id,
    string Nome,
    string Email,
    string Cpf,
    string Telefone,
    int AcessoId,
    string AcessoDescricao,
    bool Confirmado,
    DateTime DataCriacao
);

public record ListarUsuariosQuery() : IRequest<IResult>;

public class ListarUsuariosHandler : IRequestHandler<ListarUsuariosQuery, IResult>
{
    private readonly AppDbContext _context;
    public ListarUsuariosHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(ListarUsuariosQuery request, CancellationToken ct)
    {
        // Senha e token de confirmação nunca são expostos
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.Nome)
            .Select(u => new UsuarioDto(
                u.Id,
                u.Nome,
                u.Email,
                u.Cpf,
                u.Telefone,
                u.AcessoId,
                u.Acesso != null ? u.Acesso.Descricao : "",
                u.Confirmado,
                u.DataCriacao
            ))
            .ToListAsync(ct);

        return Results.Ok(usuarios);
    }
}
