using Concurso.FGV.Dominio;
using Concurso.FGV.Data.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Concurso.FGV.Data
{
    public class ConcursoFGVContext : DbContext
    {
        public DbSet<Concurso.FGV.Dominio.Concurso> Concursos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Inscricao> Inscricoes { get; set; }


        public ConcursoFGVContext(DbContextOptions<ConcursoFGVContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UsuarioMap());
            modelBuilder.ApplyConfiguration(new ConcursoMap());
            modelBuilder.ApplyConfiguration(new EnderecoMap());
            modelBuilder.ApplyConfiguration(new InscricaoMap());
        }

    }
}
