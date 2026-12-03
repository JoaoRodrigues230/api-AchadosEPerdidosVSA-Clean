using MediatR;
using API_AchadosEPerdidos.Shared.Infrastructure.Data;
using API_AchadosEPerdidos.Features.Users.ListarUsuarios;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace API_AchadosEPerdidos.Features.Users.AtualizarUsuario;

// Campos nulos são mantidos como estão (atualização parcial). Senha não é alterada aqui.
public record AtualizarUsuarioRequest(
    string? Nome,
    string? Email,
    string? Cpf,
    string? Telefone,
    int? AcessoId,
    bool? Confirmado
);

public record AtualizarUsuarioCommand(Guid Id, AtualizarUsuarioRequest Request) : IRequest<IResult>;

public class AtualizarUsuarioHandler : IRequestHandler<AtualizarUsuarioCommand, IResult>
{
    private readonly AppDbContext _context;
    public AtualizarUsuarioHandler(AppDbContext context) => _context = context;

    public async Task<IResult> Handle(AtualizarUsuarioCommand command, CancellationToken ct)
    {
        var dto = command.Request;

        var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == command.Id, ct);
        if (usuario == null)
            return Results.NotFound(new { mensagem = "Usuário não encontrado." });

        if (dto.Nome != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Nome))
                return Results.BadRequest(new { mensagem = "O nome não pode ficar vazio." });
            usuario.Nome = dto.Nome.Trim();
        }

        if (dto.Email != null)
        {
            var email = dto.Email.Trim();
            if (!email.EndsWith("@unisantos.br"))
                return Results.BadRequest(new { mensagem = "Apenas e-mails institucionais são permitidos." });

            var emailEmUso = await _context.Usuarios
                .AnyAsync(u => u.Id != command.Id && u.Email.ToLower() == email.ToLower(), ct);
            if (emailEmUso)
                return Results.Conflict(new { mensagem = "Este e-mail já está em uso por outro usuário." });

            usuario.Email = email;
        }

        if (dto.Cpf != null)
        {
            var cpfLimpo = dto.Cpf.Replace(".", "").Replace("-", "").Trim();
            if (cpfLimpo.Length != 11)
                return Results.BadRequest(new { mensagem = "O CPF deve conter exatamente 11 dígitos." });
            usuario.Cpf = dto.Cpf.Trim();
        }

        if (dto.Telefone != null)
            usuario.Telefone = dto.Telefone.Trim();

        if (dto.AcessoId.HasValue)
        {
            var acessoExiste = await _context.Acessos.AnyAsync(a => a.Id == dto.AcessoId.Value, ct);
            if (!acessoExiste)
                return Results.BadRequest(new { mensagem = "Tipo de acesso inválido." });
            usuario.AcessoId = dto.AcessoId.Value;
        }

        if (dto.Confirmado.HasValue)
            usuario.Confirmado = dto.Confirmado.Value;

        await _context.SaveChangesAsync(ct);

        var acessoDescricao = await _context.Acessos
            .Where(a => a.Id == usuario.AcessoId)
            .Select(a => a.Descricao)
            .FirstOrDefaultAsync(ct) ?? "";

        return Results.Ok(new UsuarioDto(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.Cpf,
            usuario.Telefone,
            usuario.AcessoId,
            acessoDescricao,
            usuario.Confirmado,
            usuario.DataCriacao
        ));
    }
}
