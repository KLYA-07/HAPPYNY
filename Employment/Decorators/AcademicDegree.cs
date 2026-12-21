namespace Employment.Decorators
{
    /// <summary>
    /// Декоратор, добавляющий сотруднику учёную степень.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        /// <summary>
        /// Тема диссертационной работы.
        /// </summary>
        public string DissertationTitle { get; set; }

        /// <summary>
        /// Год защиты диссертации.
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Область наук.
        /// </summary>
        public string ScienceArea { get; set; }

        /// <summary>
        /// Создаёт декоратор учёной степени для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, к которому добавляется учёная степень.</param>
        /// <param name="dissertationTitle">Тема диссертационной работы.</param>
        /// <param name="year">Год защиты диссертации.</param>
        /// <param name="scienceArea">Область наук.</param>
        internal AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        /// <summary>
        /// Возвращает информацию о сотруднике с добавлением данных об учёной степени.
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и его учёной степени.</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\n\nУЧЕНАЯ СТЕПЕНЬ:\n  Область наук: {ScienceArea}\n  Тема диссертационной работы: {DissertationTitle}\n  Год защиты: {Year}";
        }
    }
}