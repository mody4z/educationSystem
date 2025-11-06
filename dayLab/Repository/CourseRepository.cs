using dayLab.Models;
using Microsoft.EntityFrameworkCore;

namespace dayLab.Repository
{
    public class CourseRepository : ICourse
    {
        ITIDbContext context;
     public CourseRepository(ITIDbContext _context) {
        
        context = _context;
        }



        public void Add(Course entity)
        {
            context.Courses.Add(entity);
        }

        public void Delete(int id)
        {
            Course course = getbyID(id);
        
            context.Courses.Remove(course);
            
        
        }

        public List<Course> Getall()
        {
            List<Course> courses = context.Courses.Include(e=>e.Department).ToList();
            return courses;

        }

        public Course getbyID(int id)
        {
            Course course = context.Courses.FirstOrDefault(e => e.Id== id);
            return course;
        }

        public void savechange()
        {
            context.SaveChanges();
        }

        public void Update(Course entity)
        {
 
            Course course= getbyID(entity.Id);
            course.Name = entity.Name;
            course.dept_id = entity.dept_id;
            course.hours = entity.hours;
            course.degree = entity.degree;
            course.minDegree = entity.minDegree;

        }

    }
}
