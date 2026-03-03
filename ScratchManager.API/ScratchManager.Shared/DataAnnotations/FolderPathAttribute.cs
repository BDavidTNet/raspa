using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;


namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class FolderPathAttribute : ValidationAttribute
    {

        public string? FieldTitle { get; set; }

        // Permitidos: letras, números, espacios, punto, guion, guion bajo, / y \
        private static readonly Regex AllowedPathRegex = new(
            @"^[a-zA-Z0-9\s._\-:\\/]+$",
            RegexOptions.Compiled);

        public bool MustBeAbsolute { get; set; } = true;
        public bool BlockParentTraversal { get; set; } = true;

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string path = value as string ?? string.Empty;
            string propertyName = validationContext.MemberName ?? "";

            string label = !string.IsNullOrEmpty(FieldTitle)
                ? $"{FieldTitle} [{propertyName}]"
                : $"{propertyName}";

            if (string.IsNullOrWhiteSpace(path))
                return ValidationResult.Success!;

            if (!AllowedPathRegex.IsMatch(path))
                return new ValidationResult($"El campo {label} contiene caracteres no permitidos.");

            if (BlockParentTraversal && path.Contains(".."))
                return new ValidationResult($"El campo {label} no debe contener referencias a directorios padres.");

            if (MustBeAbsolute && !Path.IsPathRooted(path))
                return new ValidationResult($"El campo {label} debe ser una ruta absoluta.");

            return ValidationResult.Success!;
        }
    }

}
