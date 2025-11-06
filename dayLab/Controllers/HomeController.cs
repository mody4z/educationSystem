using System.Diagnostics;
using dayLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace dayLab.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

      
        
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("UserName", "Mody");
            HttpContext.Session.SetInt32("UserId", 23);
            return Content("Session values have been set!");
        }

        public IActionResult GetSession()
        {
            var name = HttpContext.Session.GetString("UserName");
            var id = HttpContext.Session.GetInt32("UserId");
               return Content($"Welcome back {name}, your ID is {id}");        
        }
      
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
