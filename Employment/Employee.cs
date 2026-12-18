using Employment.BankServices;
using Employment.Decorators;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Employment
{
    public abstract class Employee
    {
        public virtual string Name { get; set; }
        public virtual double BaseSalary { get; set; }
        public virtual IBankService BankService { get; set; }

        public Employee() { }
        public Employee(string name, double baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }
        public abstract string GetInfo();
        public double CaculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
        public virtual bool HasDecorator<T>() where T : EmployeeDecorator
        {
            return false;
        }
        public virtual Employee NoDecorator<T>() where T : EmployeeDecorator
        {
            return this;
        }
    }
}
