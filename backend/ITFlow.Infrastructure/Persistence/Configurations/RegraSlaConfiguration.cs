using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFlow.Infrastructure.Persistence.Configurations;

public class RegraSlaConfiguration : IEntityTypeConfiguration<RegraSla>
{
    public void Configure(EntityTypeBuilder<RegraSla> builder)
    {
        builder.ToTable("RegrasSla");

        builder.HasKey(regra => regra.Id);

        builder.Property(regra => regra.Prioridade)
            .IsRequired();

        builder.Property(regra => regra.TempoPrimeiraRespostaMinutos)
            .IsRequired();

        builder.Property(regra => regra.TempoResolucaoMinutos)
            .IsRequired();

        builder.Property(regra => regra.EquipeId)
            .IsRequired(false);

        builder.HasOne(regra => regra.Equipe)
            .WithMany()
            .HasForeignKey(regra => regra.EquipeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(regra => regra.Ativa)
            .IsRequired();

        builder.Property(regra => regra.DataCadastro)
            .IsRequired();
    }
}
