// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Entidade de domínio Usuario.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace CBTSWE2_Prova2.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(512)]
    public string Senha { get; set; } = string.Empty;

    public bool Status { get; set; } = true;
}
