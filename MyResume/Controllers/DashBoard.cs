using Microsoft.AspNetCore.Mvc;

namespace MyResume.Controllers
{
    [Controller]
    [Route("[controller]/[action]")]
    public class DashBoard : Controller
    {
        [Route("/Dash")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
