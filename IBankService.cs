using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABSIXAIS
{
    public interface IBankService
    {
        string Name { get; set; }
        double CalculateSalary(double baseSalary);
    }
}
