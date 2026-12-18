using System;
using System.Collections.Generic;
using System.Text;

namespace Employment.BankServices
{
    public static class BankServicesCatalog
    {
        public static IReadOnlyList<IBankService> AvailbaleBankServices
        {
            get
            {
                return new List<IBankService>()
                {
                    new Sberbank("Сбербанк"),
                    new Gazprombank("Газпромбанк")
                };
            }
        }
    }
}
