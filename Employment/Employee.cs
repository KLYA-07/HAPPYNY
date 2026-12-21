using Employment.BankServices;
using Employment.Decorators;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Employment
{
    /// <summary>
    /// Абстрактный базовый класс сотрудника.
    /// </summary>
    public abstract class Employee
    {
        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public virtual string Name { get; set; }

        /// <summary>
        /// Базовая зарплата сотрудника.
        /// </summary>
        public virtual double BaseSalary { get; set; }

        /// <summary>
        /// Банковский сервис для расчёта зарплаты.
        /// </summary>
        public virtual IBankService BankService { get; set; }

        /// <summary>
        /// Создаёт сотрудника с указанными данными.
        /// </summary>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        internal Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        /// <summary>
        /// Создаёт пустой экземпляр сотрудника.
        /// </summary>
        internal Employee() { }

        /// <summary>
        /// Возвращает информацию о сотруднике.
        /// </summary>
        /// <returns>Строка с информацией о сотруднике.</returns>
        public abstract string GetInfo();

        /// <summary>
        /// Рассчитывает зарплату сотрудника через банковский сервис.
        /// </summary>
        /// <returns>Итоговая зарплата после вычета комиссии банковского сервиса.</returns>
        public double CaculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}