using dayLab.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.ViewModels
{
    public class InustructorViewModel
    {
        public int ID { get; set; }
        public string? img { get; set; }

        public string Name { get; set; }
        public int salary { get; set; }
        public string address { get; set; }
         public int dept_id { get; set; }
        public int crs_id { get; set; }
        public List<Department> Departments { get; set; }
        public List<Course> Courses { get; set; }
    }
}
