using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVCApp.Models;
using DataLibrary;
using static DataLibrary.Business_Logic.EmployeeProcessor;
using DataLibrary.Models;

namespace MVCApp.Controllers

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
        public IActionResult ViewEmployee()
        {
            ViewBag.Message = "Employee Details";
            var data = LoadEmployees();
            List<Models.EmployeeModel> employees = new List<Models.EmployeeModel>();
            foreach (var row in data)
            {
                employees.Add(new Models.EmployeeModel
                {
                    EmployeeId = row.EmployeeId,
                    FirstName = row.FirstName,
                    LastName = row.LastName,
                    EmailAddress = row.EmailAddress
                });
            }


            return View(employees);
        }
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SignUp(DataLibrary.Models.EmployeeModel model)
        {
            if (ModelState.IsValid)
            {
                int recordsCreated = CreateEmployee(model.EmployeeId, model.FirstName, model.LastName, model.EmailAddress);
                return RedirectToAction("Index");
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
