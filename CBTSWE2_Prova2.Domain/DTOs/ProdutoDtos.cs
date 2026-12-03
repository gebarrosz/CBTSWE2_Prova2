// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  DTOs para operações CRUD de Produtos.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace CBTSWE2_Prova2.Domain.DTOs;

public sealed class ProdutoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public float Preco { get; set; }
    public bool Status { get; set; }
    public int IdUsuarioCadastro { get; set; }
    public string NomeUsuarioCadastro { get; set; } = string.Empty;
    public int IdUsuarioUpdate { get; set; }
    public string NomeUsuarioUpdate { get; set; } = string.Empty;
}

public sealed class ProdutoCreateRequest
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome do produto deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0.0, 99999999.99, ErrorMessage = "O preço deve ser um valor igual ou maior que zero.")]
    public float Preco { get; set; }

    public bool Status { get; set; } = true;
}

public sealed class ProdutoUpdateRequest
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "O nome do produto deve ter entre 2 e 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0.0, 99999999.99, ErrorMessage = "O preço deve ser um valor igual ou maior que zero.")]
    public float Preco { get; set; }

    public bool Status { get; set; } = true;
}

public sealed class ProdutoStatusRequest
{
    public bool Status { get; set; }
}
