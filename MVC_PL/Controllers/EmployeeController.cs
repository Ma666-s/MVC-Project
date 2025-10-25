using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_BLL.Dtos.EmployeeDtos;
using MVC_BLL.Services.DepartmentService;
using MVC_BLL.Services.EmployeeService;

namespace MVC_PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;

        public EmployeeController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IMapper mapper)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _mapper = mapper;
        }

        // ✅ عرض جميع الموظفين
        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }

        // ✅ عرض تفاصيل موظف
        public IActionResult Details(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        // ✅ إنشاء موظف جديد
        [HttpGet]
        public IActionResult Create()
        {
            var departments = _departmentService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreatedEmployeeDto dto)
        {
            if (!ModelState.IsValid)
            {
                var departments = _departmentService.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "Id", "Name");
                return View(dto);
            }

            try
            {
                _employeeService.AddEmployee(dto);
                TempData["SuccessMessage"] = "Employee has been created successfully ✅";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to create employee ❌: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ تعديل موظف
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
                return NotFound();

            var dto = _mapper.Map<UpdateEmployeeDto>(employee);
            var departments = _departmentService.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "Id", "Name");
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateEmployeeDto dto)
        {
            if (!ModelState.IsValid)
            {
                var departments = _departmentService.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "Id", "Name");
                return View(dto);
            }

            try
            {
                _employeeService.UpdateEmployee(dto);
                TempData["SuccessMessage"] = "Employee has been updated successfully ✅";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to update employee ❌: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ حذف موظف
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
                return NotFound();

            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _employeeService.DeleteEmployee(id);
                TempData["SuccessMessage"] = "Employee has been deleted successfully 🗑️";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to delete employee ❌: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
