using System;
using System.Collections.Generic;
using System.Text;

namespace Employment
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }

        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\nУЧЕНАЯ СТЕПЕНЬ:\n\tОбласть наук: {ScienceArea}\n\tТема диссертационной работы: {DissertationTitle}\n\tГод защиты: {Year}";
        }
    }
}
