using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    [Authorize]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioRepositorio _repositorio;
        public UsuarioController(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Listar()
        {
            List<Usuario> listaLeitor = await _repositorio.Listar();
            return StatusCode(StatusCodes.Status200OK, new { data = listaLeitor });
        }

        [HttpGet]
        public async Task<IActionResult> Login(string nomeUsuario, string clave)
        {
            Usuario objeto = await _repositorio.Login(nomeUsuario, clave);
            if (objeto != null)
                return StatusCode(StatusCodes.Status200OK, new { data = objeto });
            else
                return StatusCode(StatusCodes.Status404NotFound, new { data = objeto });
        }
        [HttpGet]
        public async Task<IActionResult> Buscar(int IdUsuario)
        {
            Usuario objeto = await _repositorio.Buscar(IdUsuario);
            if (objeto != null)
                return StatusCode(StatusCodes.Status200OK, new { data = objeto });
            else
                return StatusCode(StatusCodes.Status404NotFound, new { data = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody] Usuario objeto)
        {
            string resposta = await _repositorio.Salvar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] Usuario objeto)
        {
            string resposta = await _repositorio.Editar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }
        [HttpDelete]
        public async Task<IActionResult> Excluir(int IdUsuario)
        {
            int resposta = await _repositorio.Excluir(IdUsuario);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }
    }
}
