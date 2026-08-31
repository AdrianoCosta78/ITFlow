using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFlow.Infrastructure.Persistence.Configurations;

public class HistoricoChamadoConfiguration
    : IEntityTypeConfiguration<HistoricoChamado>
{
    public void Configure(
        EntityTypeBuilder<HistoricoChamado> builder)
    {
        builder.ToTable("HistoricosChamado");

        builder.HasKey(historico => historico.Id);

        builder.Property(historico => historico.ChamadoId)
            .IsRequired();

        builder.HasOne(historico => historico.Chamado)
            .WithMany()
            .HasForeignKey(historico => historico.ChamadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(historico => historico.Acao)
            .IsRequired();

        builder.Property(historico => historico.Descricao)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(historico => historico.UsuarioId)
            .IsRequired();

        builder.HasOne(historico => historico.Usuario)
            .WithMany()
            .HasForeignKey(historico => historico.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(historico => historico.DataHora)
            .IsRequired();
    }
}
