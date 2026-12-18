using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal abstract class EmployeeDecorator : Employee
    {
        public Employee Employee { get; set; }
        public EmployeeDecorator(Employee employee)
        {
            Employee = employee;
        }
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }

        public override string GetInfo()
        {
            return Employee.GetInfo();
        }
    }
}
