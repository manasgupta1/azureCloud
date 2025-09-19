using System.Diagnostics;
using AzureCloud.Models;
using Microsoft.AspNetCore.Mvc;

namespace AzureCloud.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private static List<Employee> _employees=new List<Employee>()
        { new Employee() {Id=1,Name="John" , City="New york" }, 
          new Employee() {Id=2,Name="Doe",City="Chicago" }, 
          new Employee() {Id=3,Name="Manas",City="Pune" },
        
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var emp =_employees.ToList();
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
