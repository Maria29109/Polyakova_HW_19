using Microsoft.AspNetCore.Mvc;
using Polyakova_HW_19.Data.Entities;
using Polyakova_HW_19.Models.DTO;
using Polyakova_HW_19.Services;

namespace Polyakova_HW_19.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetById([FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Employee? employee = _employeeService.GetEmployeeById((int)id);

            if (employee == null)
                return RedirectToAction("Index");

            return View(employee);
        }

        public IActionResult DeleteEmployee([FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            _employeeService.DeleteEmployeeById((int)id);

            return RedirectToAction("Index");
        }

        public IActionResult NewEmployee()
        {
            return View(new EmployeeDTO());
        }

        public IActionResult CreateEmployee([FromForm] EmployeeDTO employeeDTO)
        {
            if (!ModelState.IsValid)
                return View("NewEmployee", employeeDTO);

            try
            {
                _employeeService.CreateEmployee(employeeDTO);
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Ошибка при создании";
                return View("NewEmployee", employeeDTO);
            }

            return RedirectToAction("Index");
        }
        public IActionResult EditEmployee([FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Employee? employee = _employeeService.GetEmployeeById((int)id);

            if (employee == null)
                return RedirectToAction("Index");

            EmployeeDTO employeeDTO = new EmployeeDTO()
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email
            };

            return View(employeeDTO);

        }

        public IActionResult UpdateEmployee([FromForm] EmployeeDTO employeeDTO, [FromRoute] int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            if(!ModelState.IsValid)            
                return View("EditEmployee", employeeDTO);
           

            try
            {
                _employeeService.UpdateEmployee(employeeDTO, (int)id);
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Ошибка при создании";
                return View("EditEmployee", employeeDTO);
            }

            return RedirectToAction("Index");

        }
    }
}
