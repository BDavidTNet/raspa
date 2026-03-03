using System.ComponentModel.DataAnnotations;

namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class IntRangeEsAttribute : ValidationAttribute
    {
        public int Minimum { get; }
        public int Maximum { get; }
        public string? FieldTitle { get; set; }

        public IntRangeEsAttribute(int minimum, int maximum)
        {
            Minimum = minimum;
            Maximum = maximum;
        }

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string propertyName = validationContext.MemberName ?? "campo";
            string label = !string.IsNullOrWhiteSpace(FieldTitle)
                ? $"{FieldTitle} [{propertyName}]"
                : validationContext.DisplayName;

            if (value == null)
                return ValidationResult.Success!;

            if (value is not int intValue)
                return new ValidationResult($"El campo {label} debe ser un número entero válido.", new[] { propertyName });

            if (intValue < Minimum)
            {
                return new ValidationResult($"El campo {label} no puede ser menor que {Minimum}.", new[] { propertyName });
            }

            if (intValue > Maximum)
            {
                return new ValidationResult($"El campo {label} no puede ser mayor que {Maximum}.", new[] { propertyName });
            }

            return ValidationResult.Success!;
        }
    }



}
