using ITIMVCPL.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace ITIMVCPL.Controllers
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

            //var id = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value !;
            //return Content(id.ToString());

            //var phoneNumber = User.Claims.FirstOrDefault(c => c.Type == "PhoneNumbwe");
            //return Content(phoneNumber.Value.ToString());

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
