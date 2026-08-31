using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFlow.Infrastructure.Persistence.Configurations;

public class EquipeConfiguration : IEntityTypeConfiguration<Equipe>
{
    public void Configure(EntityTypeBuilder<Equipe> builder)
    {
        builder.ToTable("Equipes");

        builder.HasKey(equipe => equipe.Id);

        builder.Property(equipe => equipe.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(equipe => equipe.Descricao)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(equipe => equipe.Ativa)
            .IsRequired();

        builder.Property(equipe => equipe.ResponsavelId)
            .IsRequired(false);

        builder.HasOne(equipe => equipe.Responsavel)
            .WithMany()
            .HasForeignKey(equipe => equipe.ResponsavelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(equipe => equipe.DataCadastro)
            .IsRequired();

        builder.HasIndex(equipe => equipe.Nome)
            .IsUnique();
    }
}
