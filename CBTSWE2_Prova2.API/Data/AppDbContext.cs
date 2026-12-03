// ============================================================================
// Disciplina: CBTSWE2 - Prova II (IFSP Campus Cubatão)
// Professor:  Wellington Tuler Moraes
// Autores:    Luiz Felipe Gonçalves da Silva & Geovanna Barros de Assunção
// Descrição:  Contexto EF Core em memória (Usuarios e Produtos).
// ============================================================================

using CBTSWE2_Prova2.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CBTSWE2_Prova2.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nome).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Senha).IsRequired().HasMaxLength(512);
            entity.Property(u => u.Status).IsRequired();
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).IsRequired().HasMaxLength(150);
            entity.Property(p => p.Preco).IsRequired();
            entity.Property(p => p.Status).IsRequired();
            entity.Property(p => p.IdUsuarioCadastro).IsRequired();
            entity.Property(p => p.IdUsuarioUpdate).IsRequired();
        });
    }
}
