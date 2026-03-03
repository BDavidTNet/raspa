using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class PasswordAttribute : ValidationAttribute
    {
        public string? FieldTitle { get; set; }

        // Lista segura de caracteres especiales
        private const string SpecialCharacters = @"!""#$%&'()*+,\-./:;<=>?@\[\\\]^_`{|}~";

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string password = value as string ?? "";
            string propertyName = validationContext.MemberName ?? "campo";
            string label = !string.IsNullOrWhiteSpace(FieldTitle)
                ? $"{FieldTitle} [{propertyName}]"
                : validationContext.DisplayName;

            if (string.IsNullOrWhiteSpace(password))
                return ValidationResult.Success!;

            // Patrón sin longitud mínima
            string pattern = $@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[{SpecialCharacters}]).+$";

            if (!Regex.IsMatch(password, pattern))
            {
                string mensajePorDefecto = $"El campo {label} debe incluir al menos una letra mayúscula, una minúscula, un número y un carácter especial.";
                string errorMessage = string.IsNullOrEmpty(ErrorMessage)
                    ? mensajePorDefecto
                    : ErrorMessage;

                return new ValidationResult(errorMessage, new[] { propertyName });
            }

            return ValidationResult.Success!;
        }
    }

}
