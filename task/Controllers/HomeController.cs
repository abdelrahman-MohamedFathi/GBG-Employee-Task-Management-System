using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DAL.Context;
using DAL.Models;
namespace task.Controllers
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

        public IActionResult Privacy()
        {
            return View();
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var code = HttpContext.Items["ErrorCode"] ?? 500;
            var message = HttpContext.Items["ErrorMessage"] ?? "Unexpected error occurred.";

            ViewBag.ErrorCode = code;
            ViewBag.ErrorMessage = message;

            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }


    }
}
