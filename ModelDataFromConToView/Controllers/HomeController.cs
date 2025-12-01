using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ModelDataFromConToView.Models;

namespace ModelDataFromConToView.Controllers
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
            Employee emp= new Employee()
            {
                EmpName= "Bakhz",
                Designation = "Software Engineer",
                Salary= 60000
            };
            ViewData["EmployeeData"] = emp;
            return View();
        }

        public IActionResult Privacy()
        {
            var list = new List<Employee>()
            {
                new Employee(){ EmpName= "Alice", Designation= "Manager", Salary= 80000 },
                new Employee(){ EmpName= "Bob", Designation= "Developer", Salary= 70000 },
                new Employee(){ EmpName= "Charlie", Designation= "Designer", Salary= 65000 }
            };
            ViewBag.EmployeeList = list;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
