using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal class Sberbank : IBankService
    {
        public string Name { get; set; } = "Сбербанк";

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - 0.01 * baseSalary;
        }
    }
}
