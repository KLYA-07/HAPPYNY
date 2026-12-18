using System.Xml.Linq;

namespace Employment
{
    public class EmployeeDecorator: Employee
    {
        public Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee): base("name", 2, employee.BankService)
        {
            Employee = employee;
        }
    }
}
