using Employment.BankServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public static class EmployeeFactory
    {
        public static IReadOnlyList<Position> AvailablePositions
        {
            get
            {
                return new List<Position>()
                {
                    new Position(EmployeePosition.Manager, "Менеджер"),
                    new Position(EmployeePosition.Engineer, "Инженер"),
                    new Position(EmployeePosition.Scientist, "Учёный")
                };
            }
        }
        public static Employee GetEmployee(EmployeePosition type, string name, double baseSalary, IBankService bankService)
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
                    return null;
            }
        }
    }
}
