using Microsoft.EntityFrameworkCore;
 
namespace dayLab.Models
{
    public class ITIDbContext : DbContext
    {
        public ITIDbContext() { } 


        public ITIDbContext(DbContextOptions<ITIDbContext> options) : base(options)
        {
         }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Database=ITIDbContext;Trusted_Connection=True;");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // -------------------- Departments --------------------
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "C#", Manager = "Ahmed" },
                new Department { Id = 2, Name = "Java", Manager = "Mohamed" },
                new Department { Id = 3, Name = "Testing", Manager = "Ali" },
                new Department { Id = 4, Name = "DevOps", Manager = "Omar" },
                new Department { Id = 5, Name = "Python", Manager = "Salma" }
            );

            // -------------------- Courses --------------------
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "C# Basics", hours = 40, degree = 100, minDegree = 60, dept_id = 1 },
                new Course { Id = 2, Name = "C# Advanced", hours = 60, degree = 100, minDegree = 60, dept_id = 1 },
                new Course { Id = 3, Name = "Java Basics", hours = 40, degree = 100, minDegree = 60, dept_id = 2 },
                new Course { Id = 4, Name = "Java Advanced", hours = 60, degree = 100, minDegree = 60, dept_id = 2 },
                new Course { Id = 5, Name = "Testing Basics", hours = 40, degree = 100, minDegree = 60, dept_id = 3 },
                new Course { Id = 6, Name = "Testing Advanced", hours = 60, degree = 100, minDegree = 60, dept_id = 3 },
                new Course { Id = 7, Name = "DevOps Fundamentals", hours = 50, degree = 100, minDegree = 60, dept_id = 4 },
                new Course { Id = 8, Name = "Python Basics", hours = 40, degree = 100, minDegree = 60, dept_id = 5 },
                new Course { Id = 9, Name = "Python Advanced", hours = 60, degree = 100, minDegree = 60, dept_id = 5 }
            );

            // -------------------- Instructors --------------------
            modelBuilder.Entity<instrucor>().HasData(
             new instrucor { ID = 1, Name = "Ahmed", salary = 1500, address = "Cairo", dept_id = 1, crs_id = 1, img = "a.jpg" },
             new instrucor { ID = 2, Name = "Mohamed", salary = 1600, address = "Giza", dept_id = 2, crs_id = 3, img = "b.jpg" },
             new instrucor { ID = 3, Name = "Ali", salary = 1700, address = "Alex", dept_id = 3, crs_id = 5, img = "c.jpg" },
             new instrucor { ID = 4, Name = "Omar", salary = 1800, address = "Tanta", dept_id = 4, crs_id = 7, img = "d.jpg" },
             new instrucor { ID = 5, Name = "Salma", salary = 1900, address = "Mansoura", dept_id = 5, crs_id = 9, img = "e.jpg" }
         );




            // -------------------- Trainees --------------------
            modelBuilder.Entity<Trainee>().HasData(
                new Trainee
                {
                    Id = 1,
                    Name = "Trainee1",
                    img = "t1.jpg",
                    Address = "Cairo",
                    grade = 90,
                    dept_id = 1
                },
                new Trainee
                {
                    Id = 2,
                    Name = "Trainee2",
                    img = "t2.jpg",
                    Address = "Giza",
                    grade = 85,
                    dept_id = 2
                },
                new Trainee
                {
                    Id = 3,
                    Name = "Trainee3",
                    img = "t3.jpg",
                    Address = "Alex",
                    grade = 80,
                    dept_id = 3
                },
                new Trainee
                {
                    Id = 4,
                    Name = "Trainee4",
                    img = "t4.jpg",
                    Address = "Tanta",
                    grade = 75,
                    dept_id = 4
                },
                new Trainee
                {
                    Id = 5,
                    Name = "Trainee5",
                    img= "t5.jpg",
                    Address = "Mansoura",
                    grade = 95,
                    dept_id = 5
                }
            );



            // -------------------- Course Results --------------------
            modelBuilder.Entity<crsResult>().HasData(
                new crsResult { Id = 1, degree = 95, TraineeId = 1, CourseId = 1 },
                new crsResult { Id = 2, degree = 85, TraineeId = 2, CourseId = 3 },
                new crsResult { Id = 3, degree = 75, TraineeId = 3, CourseId = 5 },
                new crsResult { Id = 4, degree = 90, TraineeId = 4, CourseId = 2 },
                new crsResult { Id = 5, degree = 80, TraineeId = 5, CourseId = 4 }
            );
        }



        public DbSet<Department> Departments { get; set; }
        public DbSet<instrucor> instrucors { get; set; }
        public DbSet<Trainee> trainees { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<crsResult> crsResults { get; set; }
    }
}
