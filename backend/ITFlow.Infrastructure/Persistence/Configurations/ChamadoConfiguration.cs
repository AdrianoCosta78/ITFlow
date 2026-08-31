using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFlow.Infrastructure.Persistence.Configurations;

public class ChamadoConfiguration : IEntityTypeConfiguration<Chamado>
{
    public void Configure(EntityTypeBuilder<Chamado> builder)
    {
        builder.ToTable("Chamados");

        builder.HasKey(chamado => chamado.Id);

        builder.Property(chamado => chamado.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(chamado => chamado.Descricao)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(chamado => chamado.Urgencia)
            .IsRequired();

        builder.Property(chamado => chamado.Impacto)
            .IsRequired();

        builder.Property(chamado => chamado.Prioridade)
            .IsRequired();

        builder.Property(chamado => chamado.Status)
            .IsRequired();

        builder.Property(chamado => chamado.SolicitanteId)
            .IsRequired();
        
        builder.HasOne(chamado => chamado.Solicitante)
            .WithMany()
            .HasForeignKey(chamado => chamado.SolicitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(chamado => chamado.CategoriaId)
            .IsRequired();
        builder.HasOne(chamado => chamado.Categoria)
            .WithMany()
            .HasForeignKey(chamado => chamado.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(chamado => chamado.EquipeId)
            .IsRequired(false);

        builder.HasOne(chamado => chamado.Equipe)
            .WithMany()
            .HasForeignKey(chamado => chamado.EquipeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(chamado => chamado.DataAbertura)
            .IsRequired();

        builder.Property(chamado => chamado.TecnicoResponsavelId)
            .IsRequired(false);

        builder.HasOne(chamado => chamado.TecnicoResponsavel)
            .WithMany()
            .HasForeignKey(chamado => chamado.TecnicoResponsavelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(chamado => chamado.Solucao)
            .HasMaxLength(4000)
            .IsRequired(false);

        builder.Property(chamado => chamado.MotivoCancelamento)
            .HasMaxLength(1000)
            .IsRequired(false);
    }
}

