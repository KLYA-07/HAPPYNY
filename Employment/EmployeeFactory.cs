using Employment.BankServices;

namespace Employment
{
    /// <summary>
    /// Фабрика для создания сотрудников и получения списка должностей.
    /// </summary>
    internal static class EmployeeFactory
    {
        /// <summary>
        /// Список доступных должностей.
        /// </summary>
        internal static IReadOnlyList<Position> AvailablePositions
        {
            get
            {
                return availablePositions;
            }
        }

        /// <summary>
        /// Хранит список доступных должностей.
        /// </summary>
        private static IReadOnlyList<Position> availablePositions = new List<Position>()
        {
             new Position(EmployeePosition.Manager, "Менеджер"),
             new Position(EmployeePosition.Engineer, "Инженер"),
             new Position(EmployeePosition.Scientist, "Учёный")
        };

        /// <summary>
        /// Создаёт сотрудника указанной должности.
        /// </summary>
        /// <param name="type">Тип должности сотрудника.</param>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        /// <returns>Созданный экземпляр сотрудника указанной должности.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если передан неизвестный тип должности.</exception>
        internal static Employee CreateEmployee(EmployeePosition type, string name, double baseSalary, IBankService bankService)
        {
            switch (type)
            {
                case EmployeePosition.Engineer:
                    return new Engineer(name, baseSalary, bankService);
                case EmployeePosition.Scientist:
                    return new Scientist(name, baseSalary, bankService);
                case EmployeePosition.Manager:
                    return new Manager(name, baseSalary, bankService);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестная должность");
            }
        }
    }
}