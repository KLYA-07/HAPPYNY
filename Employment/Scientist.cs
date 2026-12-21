using Employment.BankServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    /// <summary>
    /// Сотрудник на должности учёного.
    /// </summary>
    public class Scientist : Employee
    {
        /// <summary>
        /// Создаёт учёного с указанными данными.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        internal Scientist(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }

        public override string GetInfo()
        {
            return "Должность: Ученый";
        }
    }
}