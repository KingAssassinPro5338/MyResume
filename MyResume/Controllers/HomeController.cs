using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyResume.Models;

namespace MyResume.Controllers
{
    [Controller]
    [Route("[controller]/[action]")]
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Dash()
        {
            return View("Dash_View");
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }   
}
