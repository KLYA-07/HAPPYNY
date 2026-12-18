using System;
using System.Collections.Generic;
using System.Text;

namespace Employment.Decorators
{
    public class IntermediateEnglishSertificate: EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }
        public int YearOfSertificate {  get; set; }
        public IntermediateEnglishSertificate(Employee employee, string examinationTitle, int yearOfSertificate) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\nСЕРТИФИКАТ ЗНАНИЯ АНГЛИЙСКОГО (УРОВЕНЬ INTERMEDIATE):\n  Наименование сертификата: {ExaminationTitle}\n  Год: {YearOfSertificate}";
        }
    }
}
