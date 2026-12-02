using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BibliotecaWeb.ViewComponents
{
    public class MenuUsuarioViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {

            ClaimsPrincipal claimuser = HttpContext.User;
            string nomeUsuario = "";
            if (claimuser.Identity!.IsAuthenticated)
            {
                nomeUsuario = claimuser.Claims.Where(c => c.Type == ClaimTypes.Name)!.Select(c => c.Value)!.SingleOrDefault()!;
            }

            ViewData["nomeUsuario"] = nomeUsuario;

            return View();
        }

    }
}
