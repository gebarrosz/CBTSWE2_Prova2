// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Controller REST de CRUD de Usuários (/api/usuarios).
// ============================================================================

using System.Security.Claims;
using CBTSWE2_Prova2.API.Data;
using CBTSWE2_Prova2.Domain.DTOs;
using CBTSWE2_Prova2.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CBTSWE2_Prova2.API.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize]
public sealed class UsuariosController(
    AppDbContext db,
    IPasswordHasher<Usuario> passwordHasher) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<UsuarioResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UsuarioResponse>>> Listar([FromQuery] string? busca, CancellationToken ct)
    {
        var query = db.Usuarios.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLowerInvariant();
            query = query.Where(u => u.Nome.ToLower().Contains(termo));
        }

        var usuarios = await query
            .OrderBy(u => u.Id)
            .Select(u => new UsuarioResponse
            {
                Id = u.Id,
                Nome = u.Nome,
                Status = u.Status
            })
            .ToListAsync(ct);

        return Ok(usuarios);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Usuário #{id} não encontrado." });
        }

        return Ok(new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Status = usuario.Status
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Criar([FromBody] UsuarioCreateRequest request, CancellationToken ct)
    {
        var nomeLimpo = request.Nome.Trim();
        var nomeLower = nomeLimpo.ToLowerInvariant();

        var duplicado = await db.Usuarios.AnyAsync(u => u.Nome.ToLower() == nomeLower, ct);
        if (duplicado)
        {
            return Conflict(new ApiErrorResponse
            {
                Message = $"Já existe um usuário cadastrado com o nome '{nomeLimpo}'."
            });
        }

        var usuario = new Usuario
        {
            Nome = nomeLimpo,
            Status = request.Status
        };
        usuario.Senha = passwordHasher.HashPassword(usuario, request.Senha);

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);

        var response = new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Status = usuario.Status
        };

        return CreatedAtAction(nameof(ObterPorId), new { id = usuario.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioResponse>> Atualizar(int id, [FromBody] UsuarioUpdateRequest request, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Usuário #{id} não encontrado." });
        }

        var usuarioLogadoId = ObterIdUsuarioLogado();
        if (usuario.Id == usuarioLogadoId && !request.Status)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Não é permitido inativar o próprio usuário autenticado."
            });
        }

        var nomeLimpo = request.Nome.Trim();
        var nomeLower = nomeLimpo.ToLowerInvariant();

        var duplicado = await db.Usuarios.AnyAsync(u => u.Id != id && u.Nome.ToLower() == nomeLower, ct);
        if (duplicado)
        {
            return Conflict(new ApiErrorResponse
            {
                Message = $"Já existe outro usuário cadastrado com o nome '{nomeLimpo}'."
            });
        }

        if (!string.IsNullOrWhiteSpace(request.Senha))
        {
            if (request.Senha.Length < 4 || request.Senha.Length > 100)
            {
                return BadRequest(new ApiErrorResponse
                {
                    Message = "A nova senha deve ter entre 4 e 100 caracteres."
                });
            }

            usuario.Senha = passwordHasher.HashPassword(usuario, request.Senha);
        }

        usuario.Nome = nomeLimpo;
        usuario.Status = request.Status;

        await db.SaveChangesAsync(ct);

        return Ok(new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Status = usuario.Status
        });
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Usuário #{id} não encontrado." });
        }

        var usuarioLogadoId = ObterIdUsuarioLogado();
        if (usuario.Id == usuarioLogadoId)
        {
            return BadRequest(new ApiErrorResponse
            {
                Message = "Não é permitido excluir o próprio usuário autenticado."
            });
        }

        var possuiProdutosVinculados = await db.Produtos.AnyAsync(
            p => p.IdUsuarioCadastro == id || p.IdUsuarioUpdate == id,
            ct);

        if (possuiProdutosVinculados)
        {
            return Conflict(new ApiErrorResponse
            {
                Message = "Este usuário está vinculado a produtos cadastrados ou atualizados e não pode ser excluído. Desative o status do usuário em vez de excluí-lo."
            });
        }

        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    private int ObterIdUsuarioLogado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : 0;
    }
}
