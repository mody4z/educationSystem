using System.ComponentModel.DataAnnotations.Schema;

namespace dayLab.Models
{
    public class crsResult
    {
        public int Id { get; set; }
        public int degree { get; set; }
        [ForeignKey("Trainee")]
        public int TraineeId { get; set; }
        [ForeignKey("Course")]
        public int CourseId { get; set; }

        public Trainee Trainee { get; set; }

        public Course Course { get; set; }
    }
}
