using CrudOpetaionRepositoryPattern.Models;
using CrudOpetaionRepositoryPattern.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CrudOpetaionRepositoryPattern.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService employee) {
            _service = employee;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Employee employees = await _service.GetAllAsync();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create() => View();


        [HttpPost]
        public  async Task<IActionResult> Create( Employee employee) 
        {
            if (ModelState.IsValid)
            {
                await _service.AddAsync(employee);
            }
            return View(employee); 
        
        }

        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(emp);
                return RedirectToAction(nameof(Index));
            }
            return View(emp);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
           await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
