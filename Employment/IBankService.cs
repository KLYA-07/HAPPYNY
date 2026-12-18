using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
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
