using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concurso.FGV.Data.Mappings
{
    public class ConcursoMap : IEntityTypeConfiguration<Concurso.FGV.Dominio.Concurso>
    {
        public void Configure(EntityTypeBuilder<Dominio.Concurso> builder)
        {
            builder
                .ToTable("TB_CONCURSO");

            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasColumnName("ID_CONCURSO");

            builder
                .Property(c => c.Nome)
                .HasColumnName("NOME")
                .HasMaxLength(100);

            builder
                .Property(c => c.DataAbertura)
                .HasColumnName("DT_ABERTURA");

            builder
                .Property(c => c.DataFechamento)
                .HasColumnName("DT_FECHAMENTO");

            builder
                .Property(c => c.Endereco.Id)
                .HasColumnName("ENDERECO_ID");

        }
    }
}
