using System.Xml.Linq;

namespace Employment
{
    public abstract class EmployeeDecorator: Employee
    {
        protected Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee): base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            Employee = employee;
        }
    }
}
