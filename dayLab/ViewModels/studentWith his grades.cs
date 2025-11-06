using dayLab.Models;

namespace dayLab.Controllers.ViewModels
{
    public class courseAndDegree
    {
        public string courseName { get; set; }
        public int degree { get; set; }
 
    }
    public class studentWith_his_grades
    {

        //    TraineeName = e.Trainee.Name,
        //                Courses =context.crsResults
        //                .Include(e => e.Course).Where(e => e.TraineeId == traineeID)
        //                .Select(e => new { e.Course,e.Course.Name ,e.degree
        //}).ToList()

        public string studentName { get; set; }
        public List<courseAndDegree> courses { get; set; } = new List<courseAndDegree>(); 
        public bool state { get; set; }

    }
}
