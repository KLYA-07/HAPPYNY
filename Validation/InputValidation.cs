namespace Employment
{
    /// <summary>
    /// Проверка корректности введённых пользователем данных.
    /// </summary>
    public static class InputValidation
    {
        /// <summary>
        /// Проверяет текстовое значение на пустоту и возвращает его без пробелов по краям.
        /// </summary>
        /// <param name="text">Входной текст для проверки.</param>
        /// <param name="value">Очищенное значение текста, если проверка успешна.</param>
        /// <returns>Результат проверки.</returns>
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

        /// <summary>
        /// Проверяет значение как целое неотрицательное число.
        /// </summary>
        /// <param name="text">Входной текст для проверки.</param>
        /// <param name="value">Полученное целое число, если проверка успешна.</param>
        /// <returns>Результат проверки.</returns>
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

        /// <summary>
        /// Проверяет значение как неотрицательное число с плавающей точкой.
        /// </summary>
        /// <param name="text">Входной текст для проверки.</param>
        /// <param name="value">Полученное число с плавающей точкой, если проверка успешна.</param>
        /// <returns>Результат проверки.</returns>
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