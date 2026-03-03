using System.ComponentModel.DataAnnotations;

namespace ScratchManager.Shared.DataAnnotations
{

    public class RequiredEsAttribute : ValidationEsAttribute
    {
        
        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string label = GetLabel(validationContext);

            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
            {
                return new ValidationResult($"El campo {label} es obligatorio.", new[] { validationContext.MemberName! });
            }

            return ValidationResult.Success!;
        }

    }

}
