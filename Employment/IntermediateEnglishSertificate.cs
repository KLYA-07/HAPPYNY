using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class IntermediateEnglishSertificate: EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }
        public int YearofSertificat {  get; set; }
        public IntermediateEnglishSertificate(Employee employee) : base(employee)
        {

        }
    }
}
