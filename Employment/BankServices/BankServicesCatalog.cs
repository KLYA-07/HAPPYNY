namespace Employment.BankServices
{
    /// <summary>
    /// Каталог доступных банковских сервисов.
    /// </summary>
    internal static class BankServicesCatalog
    {
        /// <summary>
        /// Список доступных банковских сервисов.
        /// </summary>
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