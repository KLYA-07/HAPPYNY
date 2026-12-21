using Employment.BankServices;

namespace Employment.Decorators
{
    /// <summary>
    /// Базовый декоратор сотрудника, оборачивающий исходный объект.
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public override string Name
        {
            get
            {
                return Employee.Name;
            }
            set
            {
                Employee.Name = value;
            }
        }

        /// <summary>
        /// Базовая зарплата сотрудника.
        /// </summary>
        public override double BaseSalary
        {
            get
            {
                return Employee.BaseSalary;
            }
            set
            {
                Employee.BaseSalary = value;
            }
        }

        /// <summary>
        /// Банковский сервис сотрудника.
        /// </summary>
        public override IBankService BankService
        {
            get
            {
                return Employee.BankService;
            }
            set
            {
                Employee.BankService = value;
            }
        }

        /// <summary>
        /// Обёрнутый сотрудник.
        /// </summary>
        protected Employee Employee { get; set; }

        /// <summary>
        /// Создаёт декоратор для указанного сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, который оборачивается декоратором.</param>
        internal EmployeeDecorator(Employee employee)
        {
            Employee = employee;
        }
    }
}