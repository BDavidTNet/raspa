using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class TextEsAttribute : ValidationAttribute
    {
        public bool AllowSpaces { get; set; } = false;
        public string? FieldTitle { get; set; }

        // Letras con acentos y signos válidos en español
        private const string LetrasConAcentos = "a-zA-ZáéíóúÁÉÍÓÚñÑ0-9";
        private const string SignosPermitidos = @"\.\:\;\¡\!\(\)\¿\?"; // escapados para regex

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string text = value as string ?? "";
            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success!;

            string propertyName = validationContext.MemberName ?? "";
            string label = !string.IsNullOrWhiteSpace(FieldTitle)
                ? $"{FieldTitle} [{propertyName}]"
                : $"{propertyName}";

            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success!;

            // Construir patrón dinámico
            string pattern = $"^[{LetrasConAcentos}{SignosPermitidos}";
            if (AllowSpaces) pattern += " ";
            pattern += "]+$";

            var regex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);

            if (!regex.IsMatch(text))
                return new ValidationResult($"El campo {label} contiene caracteres no permitidos.");

            return ValidationResult.Success!;
        }
    }


}
