using System;
using System.Collections.Generic;
using System.Text;

namespace Employment.BankServices
{
    public class Gazprombank: IBankService
    {
        public Gazprombank(string name) : base(name)
        {

        }
        public override double CalculateSalary(double baseSalary)
        {
            return base.CalculateSalary(baseSalary) * 0.985;
        }
    }
}
