// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  DTOs para operações CRUD de Usuários.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace CBTSWE2_Prova2.Domain.DTOs;

public sealed class UsuarioResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Status { get; set; }
}

public sealed class UsuarioCreateRequest
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "A senha deve ter pelo menos 4 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    public bool Status { get; set; } = true;
}

public sealed class UsuarioUpdateRequest
{
    [Required(ErrorMessage = "O nome do usuário é obrigatório.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public string? Senha { get; set; }

    public bool Status { get; set; } = true;
}
