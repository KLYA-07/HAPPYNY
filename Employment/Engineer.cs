using Employment.BankServices;

namespace Employment
{
    /// <summary>
    /// Сотрудник на должности инженера.
    /// </summary>
    public class Engineer : Employee
    {
        /// <summary>
        /// Создаёт инженера с указанными данными.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        internal Engineer(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }

        public override string GetInfo()
        {
            return "Должность: Инженер";
        }
    }
}