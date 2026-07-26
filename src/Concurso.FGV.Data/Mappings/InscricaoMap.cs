using Concurso.FGV.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Concurso.FGV.Data.Mappings
{
    public class InscricaoMap : IEntityTypeConfiguration<Inscricao>
    {
        public void Configure(EntityTypeBuilder<Inscricao> builder)
        {
            builder
                .ToTable("tb_inscricao");

            builder
                .HasKey(i => i.Id);

            builder
                .Property(i => i.Id)
                .HasColumnName("id_inscricao");

            builder
                .Property(i => i.UsuarioId)
                .HasColumnName("usuario_id");

            builder
                .HasOne(i => i.Usuario)
                .WithOne()
                .HasForeignKey<FGV.Dominio.Inscricao>(i => i.UsuarioId);

            builder
                .Property(i => i.ConcursoId)
                .HasColumnName("concurso_id");

            builder
                .HasOne(i => i.Concurso)
                .WithOne()
                .HasForeignKey<FGV.Dominio.Inscricao>(i => i.ConcursoId);

            builder
                .Property(i => i.Paga)
                .HasColumnName("paga");
        }
    }
}
