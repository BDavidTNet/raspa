using System.ComponentModel.DataAnnotations;

namespace ScratchManager.Shared.DataAnnotations
{

    public class StringLengthEsAttribute : ValidationEsAttribute
    {
        public int MaximumLength { get; }
        public int MinimumLength { get; set; } = 0;

        public StringLengthEsAttribute(int maximumLength)
        {
            MaximumLength = maximumLength;
        }

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string label = GetLabel(validationContext);

            string? text = value as string;
            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success!;

            int length = text.Length;

            if (length < MinimumLength || length > MaximumLength)
            {
                string message = MinimumLength > 0
                    ? $"El campo {label} debe tener entre {MinimumLength} y {MaximumLength} caracteres."
                    : $"El campo {label} debe tener máximo {MaximumLength} caracteres.";

                return new ValidationResult(message, new[] { validationContext.MemberName! });
            }

            return ValidationResult.Success!;
        }

    }

}
