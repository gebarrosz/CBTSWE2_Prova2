// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  DTOs de autenticação JWT.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace CBTSWE2_Prova2.Domain.DTOs;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; set; } = string.Empty;
}

public sealed class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public int UsuarioId { get; set; }
    public string Nome { get; set; } = string.Empty;
}
