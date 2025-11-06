using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int hours { get; set; }

public int degree { get; set; }
        public int minDegree { get; set; }

        [ForeignKey("Department")]
        public int dept_id { get; set; }

        public Department Department { get; set; }
        public List<instrucor> instrucors { get; set; }
        public List<crsResult> crsResults { get; set; }
    }
}
