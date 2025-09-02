using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCDemoD04.Context;
using MVCDemoD04.Models;

namespace MVCDemoD04.Controllers
{
    public class EmployeeController : Controller
    {
        /*------------------------------------------------------------------*/
        CompanyContext db = new CompanyContext();
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Index()
        {
            //var employees = db.Employees;
            var employees = db.Employees.Include(e => e.Department);
            return View(employees);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return RedirectToAction("Index");
            }
            return View(employee);
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Create()
        {
            // DeptId => Name Of Prop in Model
            // DeptName => Name Of Prop in Model
            ViewBag.Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            var existEmail = db.Employees.FirstOrDefault(e=>e.Email ==  employee.Email);
            if(existEmail is not null )
            {
                ModelState.AddModelError("", "Email Already Exist");
                ViewBag.Departments = new SelectList(db.Departments, "DeptId", "DeptName");
                return View();
            }

            // Ignore Validation Department
            ModelState.Remove("Department");
            if (employee != null && ModelState.IsValid)
            {
                db.Employees.Add(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", "All Field Required");
            ViewBag.Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
        }
        /*------------------------------------------------------------------*/
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = db.Employees.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(employee);
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            // Ignore Validation Department
            ModelState.Remove("Department");
            if (employee != null && ModelState.IsValid)
            {
                db.Employees.Update(employee);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(employee);
        }
        /*------------------------------------------------------------------*/
        public IActionResult Delete(int id)
        {
            var employee = db.Employees.Find(id);
            if (employee == null)
            {
                return RedirectToAction("Index");
            }
            db.Employees.Remove(employee);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        /*------------------------------------------------------------------*/
    }
}

