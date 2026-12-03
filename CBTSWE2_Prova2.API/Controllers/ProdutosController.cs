// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Controller REST de CRUD de Produtos (/api/produtos).
// ============================================================================

using System.Security.Claims;
using CBTSWE2_Prova2.API.Data;
using CBTSWE2_Prova2.Domain.DTOs;
using CBTSWE2_Prova2.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CBTSWE2_Prova2.API.Controllers;

[ApiController]
[Route("api/produtos")]
[Authorize]
public sealed class ProdutosController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProdutoResponse>>> Listar(
        [FromQuery] string? busca,
        [FromQuery] bool? status,
        CancellationToken ct)
    {
        var query = db.Produtos.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLowerInvariant();
            query = query.Where(p => p.Nome.ToLower().Contains(termo));
        }

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        var produtos = await query.OrderBy(p => p.Id).ToListAsync(ct);
        var mapaUsuarios = await db.Usuarios
            .AsNoTracking()
            .ToDictionaryAsync(u => u.Id, u => u.Nome, ct);

        var resposta = produtos.Select(p => MapearProduto(p, mapaUsuarios)).ToList();
        return Ok(resposta);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> ObterPorId(int id, CancellationToken ct)
    {
        var produto = await db.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produto is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Produto #{id} não encontrado." });
        }

        var mapaUsuarios = await ObterMapaUsuariosAsync(produto.IdUsuarioCadastro, produto.IdUsuarioUpdate, ct);
        return Ok(MapearProduto(produto, mapaUsuarios));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ProdutoResponse>> Criar([FromBody] ProdutoCreateRequest request, CancellationToken ct)
    {
        var usuarioLogadoId = ObterIdUsuarioLogado();
        if (usuarioLogadoId <= 0)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Usuário autenticado inválido." });
        }

        var produto = new Produto
        {
            Nome = request.Nome.Trim(),
            Preco = request.Preco,
            Status = request.Status,
            IdUsuarioCadastro = usuarioLogadoId,
            IdUsuarioUpdate = usuarioLogadoId
        };

        db.Produtos.Add(produto);
        await db.SaveChangesAsync(ct);

        var mapaUsuarios = await ObterMapaUsuariosAsync(produto.IdUsuarioCadastro, produto.IdUsuarioUpdate, ct);
        var response = MapearProduto(produto, mapaUsuarios);

        return CreatedAtAction(nameof(ObterPorId), new { id = produto.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> Atualizar(int id, [FromBody] ProdutoUpdateRequest request, CancellationToken ct)
    {
        var usuarioLogadoId = ObterIdUsuarioLogado();
        if (usuarioLogadoId <= 0)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Usuário autenticado inválido." });
        }

        var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produto is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Produto #{id} não encontrado." });
        }

        // Preserva IdUsuarioCadastro original e registra quem fez a atualização.
        produto.Nome = request.Nome.Trim();
        produto.Preco = request.Preco;
        produto.Status = request.Status;
        produto.IdUsuarioUpdate = usuarioLogadoId;

        await db.SaveChangesAsync(ct);

        var mapaUsuarios = await ObterMapaUsuariosAsync(produto.IdUsuarioCadastro, produto.IdUsuarioUpdate, ct);
        return Ok(MapearProduto(produto, mapaUsuarios));
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> AlterarStatus(int id, [FromBody] ProdutoStatusRequest request, CancellationToken ct)
    {
        var usuarioLogadoId = ObterIdUsuarioLogado();
        if (usuarioLogadoId <= 0)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Usuário autenticado inválido." });
        }

        var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produto is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Produto #{id} não encontrado." });
        }

        produto.Status = request.Status;
        produto.IdUsuarioUpdate = usuarioLogadoId;

        await db.SaveChangesAsync(ct);

        var mapaUsuarios = await ObterMapaUsuariosAsync(produto.IdUsuarioCadastro, produto.IdUsuarioUpdate, ct);
        return Ok(MapearProduto(produto, mapaUsuarios));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id, CancellationToken ct)
    {
        var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produto is null)
        {
            return NotFound(new ApiErrorResponse { Message = $"Produto #{id} não encontrado." });
        }

        db.Produtos.Remove(produto);
        await db.SaveChangesAsync(ct);

        return NoContent();
    }

    private int ObterIdUsuarioLogado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : 0;
    }

    private async Task<Dictionary<int, string>> ObterMapaUsuariosAsync(int idCadastro, int idUpdate, CancellationToken ct)
    {
        var ids = new[] { idCadastro, idUpdate }.Distinct().ToArray();
        return await db.Usuarios
            .AsNoTracking()
            .Where(u => ids.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Nome, ct);
    }

    private static ProdutoResponse MapearProduto(Produto produto, IReadOnlyDictionary<int, string> mapaUsuarios)
    {
        return new ProdutoResponse
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            Status = produto.Status,
            IdUsuarioCadastro = produto.IdUsuarioCadastro,
            NomeUsuarioCadastro = mapaUsuarios.TryGetValue(produto.IdUsuarioCadastro, out var nomeCad)
                ? nomeCad
                : $"Usuário #{produto.IdUsuarioCadastro}",
            IdUsuarioUpdate = produto.IdUsuarioUpdate,
            NomeUsuarioUpdate = mapaUsuarios.TryGetValue(produto.IdUsuarioUpdate, out var nomeUpd)
                ? nomeUpd
                : $"Usuário #{produto.IdUsuarioUpdate}"
        };
    }
}
