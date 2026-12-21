namespace Employment.BankServices
{
    public class Gazprombank : IBankService
    {
        public string Name { get; set; }

        /// <summary>
        /// Создаёт экземпляр сервиса Газпромбанка с указанным названием.
        /// </summary>
        internal Gazprombank(string name)
        {
            Name = name;
        }

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary * 0.985;
        }
    }
}