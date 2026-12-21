namespace Employment.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику сертификат знания английского языка уровня Intermediate.
    /// </summary>
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        /// <summary>
        /// Наименование сертификата.
        /// </summary>
        public string ExaminationTitle { get; set; }

        /// <summary>
        /// Год получения сертификата.
        /// </summary>
        public int YearOfSertificate { get; set; }

        /// <summary>
        /// Создаёт декоратор сертификата английского языка для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, к которому добавляется сертификат.</param>
        /// <param name="examinationTitle">Наименование сертификата.</param>
        /// <param name="yearOfSertificate">Год получения сертификата.</param>
        internal IntermediateEnglishSertificate(Employee employee, string examinationTitle, int yearOfSertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        /// <summary>
        /// Возвращает информацию о сотруднике с добавлением данных о сертификате английского языка.
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и его сертификате английского языка.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\n\nСЕРТИФИКАТ ЗНАНИЯ АНГЛИЙСКОГО (УРОВЕНЬ INTERMEDIATE):\n  Наименование сертификата: {ExaminationTitle}\n  Год: {YearOfSertificate}";
        }
    }
}