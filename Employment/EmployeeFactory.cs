using Employment.BankServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    internal static class EmployeeFactory
    {
        internal static IReadOnlyList<Position> AvailablePositions
        {
            get
            {
                return availablePositions;
            }
        }

        private static IReadOnlyList<Position> availablePositions = new List<Position>()
        {
             new Position(EmployeePosition.Manager, "Менеджер"),
             new Position(EmployeePosition.Engineer, "Инженер"),
             new Position(EmployeePosition.Scientist, "Учёный")
        };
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
