using System;
using _03EscolaApi.Escola.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _03EscolaApi.Escola.Infra.Data.EntitiesConfiguration;

public class MatriculaConfiguration : IEntityTypeConfiguration<Matricula>
{
    public void Configure(EntityTypeBuilder<Matricula> builder)
    {
      builder.HasKey(m => m.Id);
      builder.Property(m => m.UsuarioId).IsRequired();
      builder.Property(m => m.TurmaId).IsRequired();

    // um usuário para muitas matriculas
      builder.HasOne(x => x.Usuario)
        .WithMany(x => x.Matriculas)
        .HasForeignKey(x => x.UsuarioId)
        .OnDelete(DeleteBehavior.NoAction);

    // uma turma para muitas matriculas
      builder.HasOne(x => x.Turma)
        .WithMany(x => x.Matriculas)
        .HasForeignKey(x => x.TurmaId)
        .OnDelete(DeleteBehavior.NoAction);
    }
}
