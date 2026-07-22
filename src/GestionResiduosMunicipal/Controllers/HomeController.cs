using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionResiduosMunicipal.Controllers
{
    public class HomeController : Controller
    {
        [Authorize]
        public IActionResult Index() => View();

        public IActionResult Error() => View();
    }
}
