using dayLab.Models;
using dayLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace dayLab.Controllers
{
    public class instructorController : Controller
    {
ITIDbContext context = new ITIDbContext();  
        public IActionResult Index()
        {
            
            List<instrucor> Theinstructors = context.instrucors.Select(e=>e).ToList();

            return View(Theinstructors);
        }
        public IActionResult details( int id) { 
            
            instrucor instrucor = context.instrucors.Include(i => i.Department).Include(i => i.Course).Where(i => i.ID == id).FirstOrDefault();

            return View(instrucor); }

        public IActionResult ShowCourses(int dept_id) {

            List<Course> list = context.Courses.Where(c => c.dept_id == dept_id).ToList();
            
            return Json(list);
        }
        public IActionResult OpenSearchForm() {

        return View();
        }
        public IActionResult searchByName(string name)
        {
            var instructors = context.instrucors.Where(e => e.Name.Contains(name)).ToList();
            return View("OpenSearchForm", instructors);
        }
        //[HttpGet]
        //public IActionResult Add()
        //{
        //    InustructorViewModel instructor = new InustructorViewModel();

        //    instructor.Courses = context.Courses.ToList();
        //    instructor.Departments = context.Departments.ToList();

        //    return View(instructor);
        //}


     //  
        public IActionResult Add()
        {
            InustructorViewModel instructor=new InustructorViewModel();
                instructor.Courses = context.Courses.Select(c => c).ToList();
            instructor.Departments = context.Departments.Select(d => d).ToList();


            return View(instructor);
        }
        [HttpPost]
        public IActionResult SaveAdd(InustructorViewModel instructor)
        {
            if ((instructor.Name==null) || (instructor.salary==0)|| (instructor.address==null)||(instructor.dept_id==0)||(instructor.crs_id == 0) ) {
                instructor.Courses = context.Courses.Select(c => c).ToList();
                instructor.Departments = context.Departments.Select(d => d).ToList();

                return View("Add", instructor);

            }

         
            instrucor Newinstructor = new instrucor();
            Newinstructor.Name = instructor.Name;
            Newinstructor.salary = instructor.salary;
            Newinstructor.address = instructor.address;
            Newinstructor.dept_id = instructor.dept_id;
            Newinstructor.crs_id = instructor.crs_id;
            context.instrucors.Add(Newinstructor);
            context.SaveChanges();
             

            return RedirectToAction("Index");
 
        }
    }
}
