using dayLab.Models;
using dayLab.Repository;
using dayLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace dayLab.Controllers
{
    public class CourseController : Controller
    { ITIDbContext Context = new ITIDbContext();

        ICourse CourseRepository;
        IDepartment DepartmentRepository;
      public  CourseController(ICourse course,IDepartment dep) {
            CourseRepository = course;
            DepartmentRepository = dep;
        
        }
        public IActionResult Index()
        {
            List<Course> courses =CourseRepository.Getall();
            return View(courses);

        }
        public IActionResult add() {
            CourseAndDepts CAD =new CourseAndDepts();
            CAD.Departments =DepartmentRepository.Getall();
        return View(CAD);

        }
        public IActionResult Check(int mindegree, int degree) {
            if (mindegree>degree) {
                return Json(false); }
            return Json(true);
        }
        public IActionResult Delete(int id)
        {
          CourseRepository.Delete(id);
            CourseRepository.savechange();

            return RedirectToAction("Index");
        }

        public IActionResult SaveAdd(CourseAndDepts cad)
        {
            if (ModelState.IsValid==true) {

             Course c = new Course();
                c.dept_id = cad.dept_id;
                c.hours = cad.hours;
                 c.degree    =c.degree;
                c.minDegree=c.minDegree;
                c.Name = cad.Name;
                CourseRepository.Add(c);
                CourseRepository.savechange() ;
                return RedirectToAction("Index");

    }

            cad.Departments = Context.Departments.ToList();
            return View("add", cad);
        }
    }
}
