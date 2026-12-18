using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    internal class Gazprombank : IBankService
    {
        public string Name { get; set; } = "Газпромбанк";

        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - 0.015 * baseSalary;
        }
    }
}
