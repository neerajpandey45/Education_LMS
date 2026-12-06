using System;
using System.Globalization;

namespace Education_Lms.Application.Common.Validation
{
    public static class FieldType
    {
        public const int Select = 1; 
        public const int Enter = 2;  
        public const int Numeric = 3;  
    }

    public class FieldValidationException : Exception
    {
        public string ControlId { get; }

        public FieldValidationException(string message, string controlId) : base(message)
        {
            ControlId = controlId;
        }
    }

    public static class FieldValidator
    {
        public static void Check(object? value, string label, string controlId, int type, int maxLength = 0)
        {
            var text = value switch
            {
                null => "",
                Guid g => g == Guid.Empty ? "" : g.ToString(),
                int i => i == 0 ? "" : i.ToString(), _ => Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? ""
            };
            if (string.IsNullOrWhiteSpace(text))
            {
                var message = type == FieldType.Select ? $"Please select {label}." : $"Please enter {label}.";

                throw new FieldValidationException(message, controlId);
            }

            // 2. Numeric hai to number check
            if (type == FieldType.Numeric &&
                !decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out _))
                throw new FieldValidationException($"{FirstUpper(label)} must be numeric.", controlId);

            // 3. Length
            if (maxLength > 0 && text.Length > maxLength)
                throw new FieldValidationException($"{FirstUpper(label)} cannot exceed {maxLength} characters.", controlId);
        }

        private static string FirstUpper(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s.Substring(1);
    }
}