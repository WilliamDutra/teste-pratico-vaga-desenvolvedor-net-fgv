using System;
using Concurso.FGV.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concurso.FGV.Data.Mappings
{
    public class ConcursoMap : IEntityTypeConfiguration<Concurso.FGV.Dominio.Concurso>
    {
        public void Configure(EntityTypeBuilder<Dominio.Concurso> builder)
        {
            builder
                .ToTable("tb_concurso");

            builder
                .HasKey(c => c.Id);

            builder
                .Property(c => c.Id)
                .HasColumnName("id_concurso");

            builder
                .Property(c => c.Nome)
                .HasColumnName("nome")
                .HasMaxLength(100);

            builder
                .Property(c => c.DataAbertura)
                .HasColumnName("dt_abertura");

            builder
                .Property(c => c.DataFechamento)
                .HasColumnName("dt_fechamento");

            builder
                .Property(c => c.EnderecoId)
                .HasColumnName("endereco_id");
           
            builder
                .HasOne(c => c.Endereco)
                .WithOne()
                .HasForeignKey<Concurso.FGV.Dominio.Concurso>(c => c.EnderecoId);
        }
    }
}
