using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.Validation
{
    public class NoDigitStartAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string str && str.Length > 0) {
                if (char.IsDigit(str[0]))
                {
                    return new ValidationResult("can not start with the digit");
                }


             }
            return ValidationResult.Success;
        }
    }
}
