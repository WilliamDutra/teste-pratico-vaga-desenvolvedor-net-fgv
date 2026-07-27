using System;
using Concurso.FGV.Abstractions;
using Concurso.FGV.Dominio;
using Concurso.FGV.Dominio.Repositorios;
using NetDevPack.Brasil.Documentos;

namespace Concurso.FGV.Aplicacao.Inscricao
{
    public class InscricaoCommandHandler : IInscricaoCommand
    {
        private readonly IConcursoRepositorio _concursoRepositorio;

        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public InscricaoCommandHandler(IConcursoRepositorio concursoRepositorio, IUsuarioRepositorio usuarioRepositorio)
        {
            _concursoRepositorio = concursoRepositorio;
            _usuarioRepositorio = usuarioRepositorio;
        }

        public CommandResult Handle(InscricaoCommand command)
        {
            command.Validar();

            if (!command.IsValid)
                return new CommandResult(false, string.Join(",", command.Erros.ToArray()));

            try
            {

                var concursoSelecionado = _concursoRepositorio.ObterPorId(command.ConcursoId);

                if (concursoSelecionado == null)
                    return new CommandResult(false, "O concurso escolhido não existe em nossa base de dados!");

                var cpfValido = new Cpf(command.Cpf);

                var candidato = _usuarioRepositorio.ObterPorEmail(command.Email);

                if (candidato == null)
                    return new CommandResult(false, "O candidato selecionado possui cadastro!");

                var inscricao = new FGV.Dominio.Inscricao();
                inscricao.Inscrever(concursoSelecionado, candidato);

                _concursoRepositorio.Inscrever(concursoSelecionado.Id, candidato.Id);

                return new CommandResult(true, "Inscrição realizada com sucesso!");
            }
            catch (Exception ex)
            {
                return new CommandResult(false, ex.Message);
            }

        }
    }
}
