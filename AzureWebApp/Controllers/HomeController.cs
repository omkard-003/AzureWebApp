using System.Diagnostics;
using AzureWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace AzureWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private static List<Employee> _employees = new List<Employee>()
        {
            new Employee(){id = 1, name = "john",city="new york"},
            new Employee(){id = 2, name = "james",city="new orleans"},
            new Employee(){id = 3, name = "jacob",city="new york"}
        };


        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var emp = _employees.ToList();
            return View(emp);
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
