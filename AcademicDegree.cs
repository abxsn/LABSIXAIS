using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            Employee = employee;
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }
        public override string GetInfo()
        {
            return $"Учёная степень: {DissertationTitle}, {Year} года, область: {ScienceArea}";
        }
    }
}
