using Employment.BankServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class Manager: Employee
    {
        public Manager(string name, double baseSalary, IBankService bankService) : base(name, baseSalary, bankService)
        {

        }
        public override string GetInfo()
        {
            return "Должность: Менеджер";
        }
    }
}
