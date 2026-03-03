using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ScratchManager.Shared.DataAnnotations
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class SqlInjectionProtectionAttribute : ValidationAttribute
    {
        public bool StrictMode { get; set; } = false;

        // Palabras clave que se deben restringir siempre (comparación directa)
        private static readonly string[] CriticalKeywords = new[]
        {
            "SELECT", "INSERT", "DELETE", "UPDATE", "DROP", "EXEC", "EXECUTE", "MERGE", "TRUNCATE", "GRANT",
            "REVOKE", "ROLLBACK", "COMMIT", "TRANSACTION", "DBCC", "CREATE", "SHUTDOWN",
            "WAITFOR", "RAISERROR", "XP_CMDSHELL", "OPENQUERY", "OPENROWSET", "OPENXML", "OPENDATASOURCE",
            "TRIGGER", "WRITETEXT", "UPDATETEXT", "RECONFIGURE", "RESTORE", "BACKUP",
            "DISK", "DUMP", "CURRENT_USER", "SESSION_USER", "SYSTEM_USER", "IS NULL", "<>"
        };

        // Palabras clave que deben detectarse solo si están aisladas
        private static readonly string[] SensitiveKeywords = new[]
        {
            "USE", "ON", "JOIN", "FROM", "INTO", "IN", "TO", "AS", "IS", "BY", "OR", "AND", "NOT",
            "ALL", "ANY", "SOME", "LIKE", "BETWEEN", "CASE", "WHEN", "WHERE", "HAVING", "GROUP", "ORDER",
            "UNION", "INTERSECT", "EXCEPT", "OUTER", "INNER", "LEFT", "RIGHT", "FULL", "VIEW", "TABLE",
            "COLUMN", "INDEX", "KEY", "DEFAULT", "VALUES", "TOP", "DISTINCT", "WITH", "OPTION", "USER",
            "ALTER", "PROC", "PRINT", "DENY"
        };

        // Patrones sintácticos comunes usados en inyecciones
        private static readonly string[] SqlSyntaxPatterns = new[]
        {
            "--", "/*", "*/", "@@", "CHAR(", "NCHAR(", "CAST(", "CONVERT("
        };

        // Expresiones lógicas como: OR x = x, AND 'a' = 'a'
        private static readonly Regex LogicalInjectionRegex = new(
            @"(\bOR\b|\bAND\b)\s+[\w\d'""
            \[\]
            ]+\s*=\s*[\w\d'""
            \[\]
            ]+",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Expresiones como: 'x' = 'x', 1 = 1
        private static readonly Regex EqualityInjectionRegex = new(
            @"'[^']+'\s*=\s*'[^']+'|\b\d+\s*=\s*\d+\b|\b(?<var>[\w\d_]+)\s*=\s*\k<var>\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Codificaciones URL comunes para evadir validaciones
        private static readonly Regex EncodedPatternRegex = new(
            @"(%27|%3B|%3D|%2D%2D|%20OR%20|%20AND%20|%28|%29)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        protected override ValidationResult IsValid(object? value, ValidationContext validationContext)
        {
            string text = value as string ?? string.Empty;
            string propertyName = validationContext.DisplayName;

            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Success!;

            string normalizedText = text.ToUpperInvariant();

            // Detección de palabras críticas (coincidencia directa)
            bool hasCritical = CriticalKeywords.Any(k => normalizedText.Contains(k));

            // Detección de palabras sensibles (solo si están aisladas)
            bool hasSensitive = SensitiveKeywords.Any(k =>
                Regex.IsMatch(normalizedText, $@"\b{Regex.Escape(k)}\b", RegexOptions.IgnoreCase));

            // Detección de patrones sintácticos
            bool hasSyntaxPattern = SqlSyntaxPatterns.Any(p => normalizedText.Contains(p));

            // Detección de expresiones lógicas sospechosas
            bool hasLogical = LogicalInjectionRegex.IsMatch(normalizedText) || EqualityInjectionRegex.IsMatch(normalizedText);

            // Detección de codificaciones URL (modo estricto)
            bool hasEncodedPattern = StrictMode && EncodedPatternRegex.IsMatch(text);

            if (hasCritical || hasSensitive || hasSyntaxPattern || hasLogical || hasEncodedPattern)
            {
                string error = string.IsNullOrWhiteSpace(ErrorMessage)
                    ? $"El campo '{propertyName}' contiene contenido potencialmente peligroso para SQL."
                    : ErrorMessage;

                return new ValidationResult(error);
            }

            return ValidationResult.Success!;
        }
    }



}
