using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    [Authorize]
    public class LivroController : Controller
    {
        private readonly ILivroRepositorio _repositorio;
        public LivroController(ILivroRepositorio repositorio)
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
            List<Livro> listar = await _repositorio.Listar();
            return StatusCode(StatusCodes.Status200OK, new { data = listar });
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(int IdLivro)
        {
            Livro objeto = await _repositorio.Buscar(IdLivro);
            if (objeto != null)
                return StatusCode(StatusCodes.Status200OK, new { data = objeto });
            else
                return StatusCode(StatusCodes.Status404NotFound, new { data = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody] Livro objeto)
        {
            string resposta = await _repositorio.Salvar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] Livro objeto)
        {
            string resposta = await _repositorio.Editar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }
        [HttpDelete]
        public async Task<IActionResult> Excluir(int IdLivro)
        {
            int resposta = await _repositorio.Excluir(IdLivro);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

    }
}
