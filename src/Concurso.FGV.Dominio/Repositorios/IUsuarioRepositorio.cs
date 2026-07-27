using System;

namespace Concurso.FGV.Dominio.Repositorios
{
    public interface IUsuarioRepositorio
    {
        Usuario? ObterPorId(int id);

        Usuario? ObterPorEmail(string email);
    }
}
