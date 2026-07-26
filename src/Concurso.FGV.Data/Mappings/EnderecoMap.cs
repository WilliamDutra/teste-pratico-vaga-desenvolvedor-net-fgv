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
                .ToTable("tb_endereco");

            builder
                .HasKey(e => e.Id);

            builder
                .Property(e => e.Id)
                .HasColumnName("endereco_id");

            builder
                .Property(e => e.Numero)
                .HasColumnName("numero");

            builder
                .Property(e => e.Complemento)
                .HasColumnName("complemento");
        }
    }
}
