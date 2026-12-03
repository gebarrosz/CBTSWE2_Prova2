// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Entidade de domínio Produto.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace CBTSWE2_Prova2.Domain.Entities;

public class Produto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    public float Preco { get; set; }

    public bool Status { get; set; } = true;

    public int IdUsuarioCadastro { get; set; }

    public int IdUsuarioUpdate { get; set; }
}
