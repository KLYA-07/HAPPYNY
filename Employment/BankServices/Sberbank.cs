namespace Employment.BankServices
{
    public class Sberbank : IBankService
    {
        public string Name { get; set; }

        /// <summary>
        /// Создаёт экземпляр сервиса Сбербанка с указанным названием.
        /// </summary>
        internal Sberbank(string name)
        {
            Name = name;
        }

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * 0.99;
        }
    }
}