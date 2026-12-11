using Microsoft.EntityFrameworkCore;
using Chapter.API.Models;

namespace Chapter.API.Data;

public class ChapterContext : DbContext
{
    public ChapterContext(DbContextOptions<ChapterContext> options)
        : base(options)
    {
    }

    public DbSet<Livro> Livros => Set<Livro>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Livro>().ToTable("Livros");
        modelBuilder.Entity<Livro>()
            .Property(l => l.Titulo)
            .HasMaxLength(150)
            .IsUnicode(false)
            .IsRequired();

        modelBuilder.Entity<Usuario>().ToTable("Usuarios");
        modelBuilder.Entity<Usuario>()
            .Property(u => u.Email)
            .HasMaxLength(255)
            .IsUnicode(false)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Senha)
            .HasMaxLength(120)
            .IsUnicode(false)
            .IsRequired();
    }
}
