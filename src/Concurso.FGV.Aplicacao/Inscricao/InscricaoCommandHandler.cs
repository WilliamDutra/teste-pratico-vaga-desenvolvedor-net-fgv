using System;
using Concurso.FGV.Abstractions;
using Concurso.FGV.Dominio.Repositorios;

namespace Concurso.FGV.Aplicacao.Inscricao
{
    public class InscricaoCommandHandler : IInscricaoCommand
    {
        private readonly IConcursoRepositorio _concursoRepositorio;

        public InscricaoCommandHandler(IConcursoRepositorio concursoRepositorio)
        {
            _concursoRepositorio = concursoRepositorio;
        }

        public CommandResult Handle(InscricaoCommand command)
        {
            command.Validar();

            if (!command.IsValid)
                return new CommandResult(false, string.Join(",", command.Erros.ToArray()));

            var concursoSelecionado = _concursoRepositorio.ObterPorId(command.ConcursoId);

            if (concursoSelecionado == null)
                return new CommandResult(false, "O concurso escolhido não existe em nossa base de dados!");

            

            return new CommandResult(true, "Inscrição realizada com sucesso!");
        }
    }
}
