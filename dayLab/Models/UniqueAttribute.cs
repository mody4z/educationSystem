using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace dayLab.Models
{
    public class UniqueAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            ITIDbContext context = new ITIDbContext();
            CourseAndDepts courseAndDepts = validationContext.ObjectInstance as CourseAndDepts;
            string name = value as string;
            int depId= courseAndDepts.dept_id;

            var course = context.Courses.Include(e => e.Department)
                .Where(e=>e.Department.Id== depId && e.Name==name ).FirstOrDefault();
            if (course == null) {
                return ValidationResult.Success;
            }

            return new ValidationResult("the name is not unique ");

        }
    }
}
