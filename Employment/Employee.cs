using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Employment
{
    public class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }
        public Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }
        public virtual string GetInfo()
        {
            return"";
        }
        public double CaculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
