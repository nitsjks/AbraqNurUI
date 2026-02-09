using AbraqNurseryUI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace AbraqNurseryUI.Controllers
{
    [SessionCheck]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
