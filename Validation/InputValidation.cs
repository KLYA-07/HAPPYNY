using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public static class InputValidation
    {
        public static ValidationResult ValidateText(string text, out string value)
        {
            if (string.IsNullOrEmpty(text.Trim()))
            {
                value = string.Empty;
                return new ValidationResult(false, "Поле пустое.");
            }
            else
            {
                value = text.Trim();
                return new ValidationResult(true);
            }
        }

        public static ValidationResult ValidateInt(string text, out int value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue).IsValid)
            {
                if (!int.TryParse(stringValue, out int intValue) || intValue < 0 || intValue > int.MaxValue)
                {
                    value = 0;
                    return new ValidationResult(false, "В этом поле разрешены только неотрицательные числа.");
                }
                else
                {
                    value = intValue;
                    return new ValidationResult(true);
                }
            }
            else
            {
                value = 0;
                return new ValidationResult(false, "Пустое значение.");
            }
        }

        public static ValidationResult ValidateDouble(string text, out double value)
        {
            string stringValue = string.Empty;

            if (ValidateText(text, out stringValue).IsValid)
            {
                if (!double.TryParse(stringValue, out double decimalValue) || decimalValue < 0 || decimalValue > double.MaxValue)
                {
                    value = 0;
                    return new ValidationResult(false, "В этом поле разрешены только неотрицательные числа.");
                }
                else
                {
                    value = decimalValue;
                    return new ValidationResult(true);
                }
            }
            else
            {
                value = 0;
                return new ValidationResult(false, "Пустое значение.");
            }
        }
    }
}
