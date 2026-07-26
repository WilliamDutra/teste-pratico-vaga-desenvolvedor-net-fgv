using System;
using Concurso.FGV.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Concurso.FGV.Data.Mappings
{
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder
                .ToTable("tb_usuario");

            builder
                .HasKey(u => u.Id);

            builder
                .Property(u => u.Id)
                .HasColumnName("id_usuario");

            builder
                .Property(u => u.Nome)
                .HasColumnName("nome")
                .HasMaxLength(100);

            builder
                .Property(u => u.Cpf)
                .HasColumnName("cpf")
                .HasMaxLength(11);

            builder
                .Property(u => u.Email)
                .HasColumnName("email")
                .HasMaxLength(30);

            builder
                .Property(u => u.DataNascimento)
                .HasColumnName("dt_nascimento");
                
        }
    }
}
