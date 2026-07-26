using Concurso.FGV.Aplicacao.Inscricao;
using Concurso.FGV.Dominio.Repositorios;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Concurso.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConcursoController : ControllerBase
    {
        private IConcursoRepositorio _concursoRepositorio;

        private IInscricaoCommand _inscricaoCommand;

        public ConcursoController(IConcursoRepositorio concursoRepositorio, IInscricaoCommand inscricaoCommand)
        {
            _concursoRepositorio = concursoRepositorio;
            _inscricaoCommand = inscricaoCommand;
        }

        [HttpGet]
        public IActionResult ObterTodosOsConcursos()
        {
            return Ok(_concursoRepositorio.ObterTodos());   
        }

        [HttpPost]
        public IActionResult Inscrever(InscricaoCommand command)
        {
            var resultado = _inscricaoCommand.Handle(command);

            if (!resultado.Success)
                return BadRequest(resultado);

            return Ok(resultado);
        }

    }
}
