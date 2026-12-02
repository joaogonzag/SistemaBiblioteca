
using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    [Authorize]
    public class LeitorController : Controller
    {
        private readonly ILeitorRepositorio _repositorio;
        public LeitorController(ILeitorRepositorio repositorio)
        {
            _repositorio = repositorio;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Listar()
        {
            List<Leitor> listaLeitor = await _repositorio.Listar();
            return StatusCode(StatusCodes.Status200OK, new { data = listaLeitor });
        }

        [HttpGet]
        public async Task<IActionResult> Buscar(int IdLeitor)
        {
            Leitor objeto = await _repositorio.Buscar(IdLeitor);
            if (objeto != null)
                return StatusCode(StatusCodes.Status200OK, new { data = objeto });
            else
                return StatusCode(StatusCodes.Status404NotFound, new { data = objeto });
        }

        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody]Leitor objeto)
        {
            string resposta = await _repositorio.Salvar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody]Leitor objeto)
        {
            string resposta = await _repositorio.Editar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }
        [HttpDelete]
        public async Task<IActionResult> Excluir(int IdLeitor)
        {
            int resposta = await _repositorio.Excluir(IdLeitor);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

    }
}
