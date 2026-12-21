using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    /// <summary>
    /// Результат проверки введённых данных.
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// Признак успешности проверки.
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Сообщение об ошибке или пояснение результата.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Создаёт результат проверки.
        /// </summary>
        /// <param name="isValid">Признак успешности проверки.</param>
        /// <param name="message">Сообщение об ошибке или пояснение.</param>
        public ValidationResult(bool isValid, string message = "")
        {
            IsValid = isValid;
            Message = message;
        }
    }
}