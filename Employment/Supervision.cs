using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class Supervision
    {
        public IBankService GetBank(BankType type)
        {
            switch (type)
            {
                case BankType.Сбербанк:
                    return new Sberbank(type.ToString());
                case BankType.Газпромбанк:
                    return new Gazprombank(type.ToString());
                default:
                    return null;
            }
        }
        public Employee GetEmployee(EmployeeType type)
        {
            switch (type)
            {
                case EmployeeType.Инженер:
                    return new Engineer("Сергей", 2222, new Sberbank("Сбербанк"));
                case EmployeeType.Ученый:
                    return new Scientist("Сергей", 2222, new Sberbank("Сбербанк"));
                case EmployeeType.Менеджер:
                    return new Manager("Сергей", 2222, new Sberbank("Сбербанк"));
                default:
                    return null;
            }
        }
    }
}
