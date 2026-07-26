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

        public ConcursoController(IConcursoRepositorio concursoRepositorio)
        {
            _concursoRepositorio = concursoRepositorio;
        }

        [HttpGet]
        public IActionResult ObterTodosOsConcursos()
        {
            return Ok(_concursoRepositorio.ObterTodos());   
        }
    }
}
