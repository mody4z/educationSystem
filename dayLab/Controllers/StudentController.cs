using dayLab.Controllers.ViewModels;
using dayLab.Models;
using dayLab.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace dayLab.Controllers
{
    public class StudentController : Controller
    {   
        ITIDbContext context = new ITIDbContext();
        public  IActionResult StudentResult(int traineeId ,int Cid)
        {
             var student=context.crsResults.Where(t =>t.TraineeId == traineeId && t.CourseId == Cid)
                .Include(c =>  c.Course)
                .Include(t => t.Trainee)

                .Select(e => new {
                    TraineeName = e.Trainee.Name,
                    CourseName = e.Course.Name,
                    Degree = e.degree,
                    min=e.Course.minDegree
                }).FirstOrDefault();
TraineeNameAndCourseNameAndResultAndStatus res= new TraineeNameAndCourseNameAndResultAndStatus();
            res.TraineeName= student.TraineeName;
            res.CourseName= student.CourseName;
            res.Result = student.Degree;
            res.min= student.min;
            if (student.Degree>=student.min)
            {

                res.Status=true;
                res.color="green";
            }
            else
            {
                res.Status=false;
                res.color="red";
            }


            return View(res);
        }

        public IActionResult SubjectWithStudents(int Cid)
        {
            var courseWithStudents = context.crsResults.Where(c => c.CourseId == Cid)
                .Include(e => e.Trainee)
                .Include(e => e.Course)
                .Select(e => new
                {
                    subjectName = e.Course.Name,
                    students = context.crsResults.Include(e => e.Trainee)
                .Where(e => e.CourseId == Cid)
                .Select(e => e.Trainee.Name).ToList()

                }).FirstOrDefault();
            subiectwith_Students sws = new subiectwith_Students();
      
                sws.subiectName = courseWithStudents.subjectName;
                foreach (var student in courseWithStudents.students)
                {
                    sws.students.Add(student);
                }
            


            return View(sws);
             
        }
        public IActionResult SrudentAndHisGrade( int traineeID)
        {
            var student = context.crsResults.Where(crs => crs.TraineeId == traineeID)
                  .Include(c => c.Course)
                    .Include(t => t.Trainee)
                    .Select(e => new
                             {
                            TraineeName = e.Trainee.Name,
                            Courses = context.crsResults
                                .Include(e => e.Course)
                                .Where(e => e.TraineeId == traineeID)
                                .Select(e => new { e.Course.Name, e.degree })
                                .ToList()
                        })
                        .FirstOrDefault();

            studentWith_his_grades shg = new studentWith_his_grades();

            shg.studentName = student.TraineeName;

            foreach (var item in student.Courses)
            {
                shg.courses.Add(new courseAndDegree {courseName=item.Name,degree=item.degree });
            }
            return View(shg);
        }
    }
}
