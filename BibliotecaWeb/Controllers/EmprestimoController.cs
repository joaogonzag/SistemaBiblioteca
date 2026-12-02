using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    [Authorize]
    public class EmprestimoController : Controller
    {
        private readonly IEmprestimoRepositorio _repositorio;
        public EmprestimoController(IEmprestimoRepositorio repositorio)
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
            List<Emprestimo> listar = await _repositorio.Listar();
            return StatusCode(StatusCodes.Status200OK, new { data = listar });
        }

        [HttpGet]
        public async Task<IActionResult> PesquisarLeitor(string buscar)
        {
            List<Leitor> listar = await _repositorio.PesquisarLeitor(buscar);
            return StatusCode(StatusCodes.Status200OK, listar);
        }
        [HttpGet]
        public async Task<IActionResult> PesquisarLivro(string buscar)
        {
            List<Livro> listar = await _repositorio.PesquisarLivro(buscar);
            return StatusCode(StatusCodes.Status200OK, listar);
        }


        [HttpPost]
        public async Task<IActionResult> Salvar([FromBody]Emprestimo objeto)
        {
            string resposta = await _repositorio.Salvar(objeto);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

        [HttpGet]
        public async Task<IActionResult> Devolver(int IdEmprestimo)
        {
            int resposta = await _repositorio.Devolver(IdEmprestimo);
            return StatusCode(StatusCodes.Status200OK, new {data = resposta });
        }

        [HttpGet]
        public async Task<IActionResult> Cancelar(int IdEmprestimo)
        {
            int resposta = await _repositorio.Cancelar(IdEmprestimo);
            return StatusCode(StatusCodes.Status200OK, new { data = resposta });
        }

    }
}
