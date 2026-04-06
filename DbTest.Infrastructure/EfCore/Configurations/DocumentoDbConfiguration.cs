using DbTest.Infrastructure.EfCore.DbClasses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DbTest.Infrastructure.EfCore.Configurations;

public class DocumentoDbConfiguration : IEntityTypeConfiguration<DocumentoDb>
{
    public void Configure(EntityTypeBuilder<DocumentoDb> builder)
    {
        builder.ToTable("Documenti");
        
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Nome);
        builder.Property(d => d.Descrizione);
        builder.Property(d => d.Progressivo);

        builder.HasMany<RevisioneDb>(d => d.Revisioni)
            .WithOne()
            .HasForeignKey(r => r.DocumentoId); 
    }
}

public class RevisioneDbConfiguration : IEntityTypeConfiguration<RevisioneDb>
{
    public void Configure(EntityTypeBuilder<RevisioneDb> builder)
    {
        builder.ToTable("Revisioni");
        
        builder.HasKey(d => d.Id);
        builder.Property(r => r.DocumentoId)
            .HasColumnName("IdDocumento");
        builder.Property(d => d.Motivazione);
        builder.Property(d => d.Denominazione);
    }
}