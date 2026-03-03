using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ScratchManager.Shared.DataAnnotations
{

    public class AlphanumericEsAttribute : ValidationEsAttribute
    {
        public bool AllowSpaces { get; set; } = false;
        public bool Es { get; set; } = false;
        public string ExtraCharacters { get; set; } = "";

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string text = value as string ?? "";
            string propertyName = validationContext.MemberName ?? "campo";
            string label = GetLabel(validationContext);

            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success!;

            // Construir patrón base
            string basePattern = Es ? @"\p{L}|\p{N}" : @"[a-zA-Z0-9]";

            // Agregar espacio si se permite
            if (AllowSpaces)
                basePattern += "| ";

            // Agregar caracteres extra como alternativas individuales
            var extraChars = ExtraCharacters.ToCharArray().Select(c => Regex.Escape(c.ToString()));

            string extrasPattern = string.Join("|", extraChars);

            // Combinar todo en un patrón con grupo de alternativas
            string finalPattern = $"^({basePattern}|{extrasPattern})+$";

            // Validar
            if (!Regex.IsMatch(text, finalPattern))
            {
                string mensajePorDefecto = $"El campo {label} debe contener únicamente caracteres alfanuméricos";
                if (Es)
                    mensajePorDefecto += " válidos en español";
                if (AllowSpaces)
                    mensajePorDefecto += " o espacios";
                if (!string.IsNullOrEmpty(ExtraCharacters))
                    mensajePorDefecto += $" o los siguientes caracteres adicionales: {ExtraCharacters}";

                string errorMessage = string.IsNullOrEmpty(ErrorMessage)
                    ? mensajePorDefecto + "."
                    : ErrorMessage;

                return new ValidationResult(errorMessage, new[] { propertyName });
            }

            return ValidationResult.Success!;
        }
    }

}
