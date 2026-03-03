using System.ComponentModel.DataAnnotations;

namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class DateRangeEsAttribute : ValidationAttribute
    {
        public DateOnly? MinimumDate { get; set; }
        public DateOnly? MaximumDate { get; set; }
        public string? FieldTitle { get; set; }
        public bool MinimumToday { get; set; } = false;

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string propertyName = validationContext.MemberName ?? "";
            string label = !string.IsNullOrWhiteSpace(FieldTitle)
                ? $"{FieldTitle} [{propertyName}]"
                : $"{propertyName}";

            if (value == null)
                return ValidationResult.Success!;

            if (value is not DateOnly fecha)
                return new ValidationResult($"El campo {label} no tiene un formato de fecha válido.", new[] { propertyName });

            var fechaMinima = MinimumToday ? DateOnly.FromDateTime(DateTime.Today) : MinimumDate;

            if (fechaMinima.HasValue && fecha < fechaMinima.Value)
            {
                return new ValidationResult($"El campo {label} no puede ser anterior a {fechaMinima:dd/MM/yyyy}.", new[] { propertyName });
            }

            if (MaximumDate.HasValue && fecha > MaximumDate.Value)
            {
                return new ValidationResult($"El campo {label} no puede ser posterior a {MaximumDate:dd/MM/yyyy}.", new[] { propertyName });
            }

            return ValidationResult.Success!;
        }
    }

}
