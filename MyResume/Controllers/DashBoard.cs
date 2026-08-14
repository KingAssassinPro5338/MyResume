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

        [Route("/Dash/Skills")]
        public IActionResult Skills()
        {
            return View();
        }

        [Route("/Dash/Projects")]
        public IActionResult Projects()
        {
            return View();
        }

        [Route("/Dash/AboutMe")]
        public IActionResult AboutMe()
        {
            return View();
        }

        [Route("/Dash/PreviewDiv")]
        public IActionResult PreviewDiv()
        {
            return View();
        }
    }
}
