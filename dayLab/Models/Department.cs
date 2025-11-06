namespace dayLab.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }


        public List<instrucor> instrucors { get; set; }
        public List<Course> Courses { get; set; }
        public List<Trainee> trainees { get; set; }
    }
}
