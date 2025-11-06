using System.ComponentModel.DataAnnotations;

namespace dayLab.Models
{
    public class ThreeOursAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
             int hours = (int)value;


            if (hours%3==0 )
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("the hours is not devided by three");
            }

        }
    }
}
