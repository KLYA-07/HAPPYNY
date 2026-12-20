namespace Employment.BankServices
{
    internal static class BankServicesCatalog
    {
        internal static IReadOnlyList<IBankService> AvailbaleBankServices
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
