using System;
using Microsoft.EntityFrameworkCore;
using Concurso.FGV.Dominio.Repositorios;

namespace Concurso.FGV.Data.Repositorios
{
    public class ConcursoRepositorio : IConcursoRepositorio
    {
        private readonly ConcursoFGVContext _dbContext;

        public ConcursoRepositorio(ConcursoFGVContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Dominio.Concurso? ObterPorId(int id)
        {
            return _dbContext.Concursos.AsNoTracking()
                                       .FirstOrDefault(c => c.Id == id);
        }

        public List<Concurso.FGV.Dominio.Concurso> ObterTodos()
        {
            return _dbContext.Concursos.AsNoTracking()
                                        .ToList();
        }
    }
}
