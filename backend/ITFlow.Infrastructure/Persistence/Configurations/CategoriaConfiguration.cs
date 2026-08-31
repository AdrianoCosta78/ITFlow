using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITFlow.Infrastructure.Persistence.Configurations;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(categoria => categoria.Id);

        builder.Property(categoria => categoria.Nome)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(categoria => categoria.Descricao)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(categoria => categoria.Ativa)
            .IsRequired();

        builder.Property(categoria => categoria.EquipeId)
            .IsRequired(false);

        builder.HasOne(categoria => categoria.Equipe)
            .WithMany()
            .HasForeignKey(categoria => categoria.EquipeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(categoria => categoria.DataCadastro)
            .IsRequired();

        builder.HasIndex(categoria => categoria.Nome)
            .IsUnique();
    }
}
