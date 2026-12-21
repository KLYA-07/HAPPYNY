using Employment.BankServices;

namespace Employment
{
    /// <summary>
    /// Сотрудник на должности менеджера.
    /// </summary>
    public class Manager : Employee
    {
        /// <summary>
        /// Создаёт менеджера с указанными данными.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        internal Manager(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }

        public override string GetInfo()
        {
            return "Должность: Менеджер";
        }
    }
}