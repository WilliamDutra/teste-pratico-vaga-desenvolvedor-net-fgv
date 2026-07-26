using System;

namespace Concurso.FGV.Dominio.Repositorios
{
    public interface IConcursoRepositorio
    {
        Concurso? ObterPorId(int id);

        List<Concurso> ObterTodos();
    }
}
