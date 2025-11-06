using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.Models
{
    public class Trainee
    {
        public int Id { get; set; }
        public string Name { get; set; }
         public string img { get; set; }
        public string Address { get; set; }

        public int grade { get; set; }


        [ForeignKey("Department")]
        public int dept_id { get; set; }

        public Department Department { get; set; }

        public List<crsResult> crsResults { get; set; }
    }
}
