using _03EscolaApi.Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace _03EscolaApi.Escola.Infra.Data.context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    public DbSet<Curso> Curso {get;set;}
    public DbSet<Matricula> Matricula {get;set;}
    public DbSet<Nota> Nota {get;set;}
    public DbSet<Turma> Turma {get;set;}
    public DbSet<Usuario> Usuario {get;set;}
    
    // método que vai criar e configurar um modelo de tabela/entidade no banco de dados
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

}
