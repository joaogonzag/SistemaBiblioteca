using Microsoft.AspNetCore.Mvc;

namespace BibliotecaWeb.Controllers
{
    public class ErroController : Controller
    {
        [Route("Erro/{statusCode}")]
        public IActionResult Index(int statusCode)
        {
            if (statusCode == 404)
            {
                return View("NotFound");
            }

            return View("Error");
        }
    }
}
