using Microsoft.AspNetCore.Mvc;

namespace GymG01.Controllers
{
    public class MemberShipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
