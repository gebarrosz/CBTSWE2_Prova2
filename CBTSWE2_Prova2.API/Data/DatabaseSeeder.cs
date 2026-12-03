// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Carga inicial (seed) do banco de dados em memória.
// ============================================================================

using CBTSWE2_Prova2.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CBTSWE2_Prova2.API.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<Usuario> passwordHasher)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Usuarios.AnyAsync())
        {
            return;
        }

        var admin = new Usuario { Nome = "admin", Status = true };
        admin.Senha = passwordHasher.HashPassword(admin, "admin123");

        var luiz = new Usuario { Nome = "luiz", Status = true };
        luiz.Senha = passwordHasher.HashPassword(luiz, "123456");

        var geovanna = new Usuario { Nome = "geovanna", Status = true };
        geovanna.Senha = passwordHasher.HashPassword(geovanna, "123456");

        db.Usuarios.AddRange(admin, luiz, geovanna);
        await db.SaveChangesAsync();

        var produtosIniciais = new List<Produto>
        {
            new()
            {
                Nome = "Notebook Dell Inspiron 15",
                Preco = 3899.90f,
                Status = true,
                IdUsuarioCadastro = admin.Id,
                IdUsuarioUpdate = admin.Id
            },
            new()
            {
                Nome = "Mouse Sem Fio Logitech MX",
                Preco = 289.50f,
                Status = true,
                IdUsuarioCadastro = admin.Id,
                IdUsuarioUpdate = admin.Id
            },
            new()
            {
                Nome = "Teclado Mecânico Keychron K2",
                Preco = 549.00f,
                Status = true,
                IdUsuarioCadastro = admin.Id,
                IdUsuarioUpdate = admin.Id
            },
            new()
            {
                Nome = "Monitor Ultrawide 29\" LG",
                Preco = 1299.00f,
                Status = false,
                IdUsuarioCadastro = admin.Id,
                IdUsuarioUpdate = admin.Id
            }
        };

        db.Produtos.AddRange(produtosIniciais);
        await db.SaveChangesAsync();
    }
}
