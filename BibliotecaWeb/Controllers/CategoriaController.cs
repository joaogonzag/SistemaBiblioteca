using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaWeb.Controllers
{
    [Authorize]
    public class CategoriaController : Controller
    {
        private readonly ICategoriaRepositorio _repositorio;
        public CategoriaController(ICategoriaRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<Categoria> listar = await _repositorio.Listar();
            return StatusCode(StatusCodes.Status200OK, new { data = listar });
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(int IdCategoria)
        {
            Categoria objeto = await _repositorio.Buscar(IdCategoria);
            if (objeto != null)
                return StatusCode(StatusCodes.Status200OK, new { data = objeto });
            else
                return StatusCode(StatusCodes.Status404NotFound, new { data = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody]Categoria objeto)
        {
            string resposta = await _repositorio.Salvar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }


        [HttpPut]
        public async Task<IActionResult> Editar([FromBody]Categoria objeto)
        {
            string resposta = await _repositorio.Editar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

        [HttpDelete]
        public async Task<IActionResult> Excluir(int IdCategoria)
        {
            int resposta = await _repositorio.Excluir(IdCategoria);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }
    }
}
