using Humanizer;
using Microsoft.AspNetCore.Mvc;
using MVC_BLL.Dtos.DepartmentDtos;
using MVC_BLL.Services.DepartmentService;
using MVC_PL.View_Models.DepartmentVms;

namespace MVC_PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService departmentService;
        private readonly ILogger<DepartmentController> logger;
        private readonly IWebHostEnvironment webHost;

        public DepartmentController(IDepartmentService department, ILogger<DepartmentController> logger, IWebHostEnvironment webHost)
        {
            this.departmentService = department;
            this.logger = logger;
            this.webHost = webHost;
        }
        public IActionResult Index()
        {
            var Depts = departmentService.GetAllDepartments();
            return View(Depts);
        }
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentCreatedDto dto)
        {
           try
            {
                if (ModelState.IsValid)
                {
                    int Result = departmentService.AddDepartment(dto);
                    if (Result > 0) {
                        TempData["SuccessMessage"] = "✅ Department added successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Can not Created");

                    }
                    return View(dto);
                }
                else
                {
                    return View(dto);
                }
            }
            catch(Exception ex)
            {
                if(webHost.IsDevelopment())
                {
                    logger.LogError(ex.Message);
                    return View(dto);
                }
                else
                {
                    throw;
                }
            }
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return BadRequest();

            var Department = departmentService.GetDepartmentById(id.Value);
            if (Department == null) return NotFound();
            return View(Department);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return BadRequest();

            var Department = departmentService.GetDepartmentById(id.Value);
            if (Department == null) return NotFound();
            var ViewDepartment = new DepartmentViewModel()
            {
                Id = Department.Id,
                Name = Department.Name,
                Description = Department.Description,
                Code = Department.Code,
            };
            return View(ViewDepartment);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int? id, DepartmentViewModel model)
        {
            if(!ModelState.IsValid) return View(model);
            var Department = new UpdateDepartmentDto()
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                Code = model.Code,
            };
            try
            {
                if (ModelState.IsValid)
                {
                    int Result = departmentService.UpdateDepartment(Department);
                    if (Result > 0)
                    {
                        TempData["SuccessMessage"] = "📝 Department updated successfully!";
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department Can not Created");

                    }
                    return View(model);
                }
                else
                {
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                if (webHost.IsDevelopment())
                {
                    logger.LogError(ex.Message);
                    return View(model);
                }
                else
                {
                    throw;
                }
            }
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id is null) return BadRequest();
            var Department = departmentService.GetDepartmentById(id.Value);
            if (Department is null) return NotFound();
            return View(Department);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int DeptId)
        {
            var Message = string.Empty;
            try
            {
                var IsDeleted = departmentService.DeleteDepartment(DeptId);
                if (IsDeleted != null)
                {
                    TempData["SuccessMessage"] = "🗑️ Department deleted successfully!";
                    return RedirectToAction("Index");
                }
                Message = "Department is Not Deleted";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                Message = webHost.IsDevelopment() ? ex.Message : "An Error has been occured during delete the Department";
            }
            ModelState.AddModelError(string.Empty, Message);
            return RedirectToAction(nameof(Delete), new { Id = DeptId });

        }
    }
}
