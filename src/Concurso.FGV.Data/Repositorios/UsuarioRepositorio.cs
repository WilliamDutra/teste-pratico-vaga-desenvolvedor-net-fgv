using Concurso.FGV.Dominio;
using Concurso.FGV.Dominio.Repositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Concurso.FGV.Data.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ConcursoFGVContext _dbContext;

        public UsuarioRepositorio(ConcursoFGVContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Usuario? ObterPorId(int id)
        {
            return _dbContext.Usuarios.AsNoTracking()
                .FirstOrDefault(e => e.Id == id);
        }

        public Usuario? ObterPorEmail(string email)
        {
            return _dbContext.Usuarios.AsNoTracking()
                                    .FirstOrDefault(e => e.Email.Equals(email));
        }
    }
}
