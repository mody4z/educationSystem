using System.ComponentModel.DataAnnotations;

namespace dayLab.Models
{
    public class underTheDegreeAttribute :ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            CourseAndDepts courseAndDepts = validationContext.ObjectInstance as CourseAndDepts;
            int minDegree = (int)value;
            int maxDegree = courseAndDepts.degree;

            if (minDegree > maxDegree)
            {
                return new ValidationResult("the MinDegree is more than the degree");

            }
            else
            {
                return ValidationResult.Success;

            }

        }
    }
}
