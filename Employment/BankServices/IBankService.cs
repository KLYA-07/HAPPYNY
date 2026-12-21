namespace Employment.BankServices
{
    /// <summary>
    /// Интерфейс банковского сервиса для расчёта зарплаты.
    /// </summary>
    public interface IBankService
    {
        /// <summary>
        /// Название банковского сервиса.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Рассчитывает итоговую зарплату с учётом комиссии сервиса.
        /// </summary>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <returns>Итоговая зарплата после вычета комиссии.</returns>
        public double CalculateSalary(double baseSalary);
    }
}