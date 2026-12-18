using Employment.BankServices;
using System.Xml.Linq;

namespace Employment.Decorators
{
    public abstract class EmployeeDecorator: Employee
    {
        public override string Name
        {
            get
            {
                return Employee.Name;
            }
            set
            {
                Employee.Name = value;
            }
        }
        public override double BaseSalary
        {
            get
            {
                return Employee.BaseSalary;
            }
            set
            {
                Employee.BaseSalary = value;
            }
        }
        public override IBankService BankService
        {
            get
            {
                return Employee.BankService;
            }
            set
            {
                Employee.BankService = value;
            }
        }

        protected Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee)
        {
            Employee = employee;
        }

        public override bool HasDecorator<T>()
        {
            return this is T || Employee.HasDecorator<T>();
        }

        public override Employee NoDecorator<T>()
        {
            Employee = Employee.NoDecorator<T>();
            return (this is T) ? Employee : this;
        }
    }
}
