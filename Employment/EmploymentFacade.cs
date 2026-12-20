using Employment.BankServices;
using Employment.Decorators;
using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class EmploymentFacade
    {
        public IReadOnlyList<Position> GetPositions()
        {
            return EmployeeFactory.AvailablePositions;
        }

        public IReadOnlyList<IBankService> GetBankServices()
        {
            return BankServicesCatalog.AvailbaleBankServices;
        }

        public Employee CreateEmployee(EmployeePosition position, string name, double baseSalary, IBankService bankService)
        {
            return EmployeeFactory.CreateEmployee(position, name, baseSalary, bankService);
        }

        public void ChangeBankService(Employee employee, IBankService bankService)
        {
            employee.BankService = bankService;
        }
        public Employee AddEnglishSertificate(Employee employee, string examinationTitle, int yearOfSertificate)
        {
            Employee clear = employee.NoDecorator<IntermediateEnglishSertificate>();
            return new IntermediateEnglishSertificate(clear, examinationTitle, yearOfSertificate);
        }
        public Employee AddAcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea)
        {
            Employee clear = employee.NoDecorator<AcademicDegree>();
            return new AcademicDegree(clear, dissertationTitle, year, scienceArea);
        }
    }
}
