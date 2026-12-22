using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.BLL;
using EmployeeManagement.Models;

namespace EmployeeManagement.web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService _service;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(
            EmployeeService service,
            ILogger<EmployeeController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter valid employee details."
                });
            }

            try
            {
                bool result = _service.SaveEmployee(employee);

                return Json(new
                {
                    success = result,
                    message = result
                        ? "Employee saved successfully."
                        : "Failed to save employee."
                });
            }
            catch (ArgumentException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message, "Employee insertion failed.");

                return Json(new
                {
                    success = false,
                    message = "Unable to save employee. Please try again."
                });
            }
        }
    }
}