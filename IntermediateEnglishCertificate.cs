using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal class IntermediateEnglishCertificate : EmployeeDecorator
    {
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle, int yearOfSertificate) : base(employee)
        {
            Employee = employee;
            ExaminationTitle = examinationTitle;
            YearOfSertificate = yearOfSertificate;
        }

        public string ExaminationTitle { get; set; }
        public int YearOfSertificate { get; set; }
        public override string GetInfo()
        {
            return $"Сертификат любительского знания английского языка: {ExaminationTitle}, {YearOfSertificate} года";
        }
    }
}
