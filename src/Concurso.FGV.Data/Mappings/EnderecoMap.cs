using System;
using Concurso.FGV.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concurso.FGV.Data.Mappings
{
    public class EnderecoMap : IEntityTypeConfiguration<Endereco>
    {
        public void Configure(EntityTypeBuilder<Endereco> builder)
        {
            builder
                .ToTable("TB_ENDERECO");

            builder
                .HasKey(e => e.Id);

            builder
                .Property(e => e.Id)
                .HasColumnName("ENDERECO_ID");

            builder
                .Property(e => e.Numero)
                .HasColumnName("NUMERO");

            builder
                .Property(e => e.Complemento)
                .HasColumnName("COMPLEMENTO");
        }
    }
}
