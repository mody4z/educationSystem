using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.Models
{
    public class instrucor
    {
        public int ID  { get; set; }
        public string? img { get; set; }   

        public string Name { get; set; }
   public int salary { get; set; }
        public string address { get; set; }


        [ForeignKey("Department")]
        public int dept_id { get; set; }

        [ForeignKey("Course")]

        public int  crs_id { get; set; }

        public Department Department { get; set; }
        public Course Course { get; set; }



    }
}
