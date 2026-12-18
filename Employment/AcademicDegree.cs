using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class AcademicDegree:EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }
        public AcademicDegree(Employee employee) : base(employee)
        {

        }
    }
}
