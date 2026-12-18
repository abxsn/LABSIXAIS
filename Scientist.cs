using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal class Scientist : Employee
    {
        public override double CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }

        public override string GetInfo()
        {
            return "Учёный";
        }
    }
}
