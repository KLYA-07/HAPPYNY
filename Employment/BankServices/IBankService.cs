using System;
using System.Collections.Generic;
using System.Text;

namespace Employment.BankServices
{
    public class IBankService
    {
        public string Name { get; set; }
        public IBankService(string name) {
            Name = name;
        }
        public virtual double CalculateSalary(double baseSalary)
        {
            return baseSalary;
        }
    }
}
