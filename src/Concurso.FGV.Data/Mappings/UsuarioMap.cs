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
                .HasKey(u => u.Id);

            builder
                .Property(u => u.Id)
                .HasColumnName("ID_USUARIO");

            builder
                .Property(u => u.Nome)
                .HasColumnName("NOME")
                .HasMaxLength(100);

            builder
                .Property(u => u.Cpf)
                .HasColumnName("CPF")
                .HasMaxLength(11);

            builder
                .Property(u => u.Email)
                .HasColumnName("EMAIL")
                .HasMaxLength(30);

            builder
                .Property(u => u.DataNascimento)
                .HasColumnName("DT_NASCIMENTO");
                
        }
    }
}
