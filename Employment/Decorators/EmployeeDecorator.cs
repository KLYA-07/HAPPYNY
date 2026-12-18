using System.Xml.Linq;

namespace Employment.Decorators
{
    public abstract class EmployeeDecorator: Employee
    {
        protected Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee): base(employee.Name, employee.BaseSalary, employee.BankService)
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
