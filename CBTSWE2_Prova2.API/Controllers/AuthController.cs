// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Controller de autenticação JWT (/api/auth).
// ============================================================================

using System.Security.Claims;
using CBTSWE2_Prova2.API.Data;
using CBTSWE2_Prova2.API.Services;
using CBTSWE2_Prova2.Domain.DTOs;
using CBTSWE2_Prova2.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CBTSWE2_Prova2.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    AppDbContext db,
    IPasswordHasher<Usuario> passwordHasher,
    ITokenService tokenService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var nomeNormalizado = request.Nome.Trim().ToLowerInvariant();

        var usuario = await db.Usuarios
            .FirstOrDefaultAsync(u => u.Nome.ToLower() == nomeNormalizado, ct);

        if (usuario is null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Message = "Usuário ou senha inválidos."
            });
        }

        var verification = passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, request.Senha);
        if (verification == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Message = "Usuário ou senha inválidos."
            });
        }

        if (!usuario.Status)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ApiErrorResponse
            {
                Message = "Usuário inativo. Contate o administrador para reativar seu acesso."
            });
        }

        var (token, expiresAtUtc) = tokenService.GenerateToken(usuario);

        return Ok(new LoginResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome
        });
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var userId))
        {
            return Unauthorized(new ApiErrorResponse { Message = "Token inválido." });
        }

        var usuario = await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (usuario is null)
        {
            return Unauthorized(new ApiErrorResponse { Message = "Usuário não encontrado." });
        }

        return Ok(new UsuarioResponse
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Status = usuario.Status
        });
    }
}
