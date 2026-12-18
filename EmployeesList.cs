using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LABSIXAIS
{
    public partial class EmployeesList : Form
    {
        List<Employee> employees;
        public EmployeesList(List<Employee> employees)
        {
            InitializeComponent();
            this.employees = employees;
            FillList();
        }
        void FillList()
        {
            list.Rows.Clear();
            foreach(Employee employee in employees)
            {
                if(!(employee is AcademicDegree) && !(employee is IntermediateEnglishCertificate))
                {
                    list.Rows.Add(employee.Name, employee.GetInfo(), employee.BaseSalary, employee.BankService.Name, employee.CalculateSalary());
                }
            }
        }

    }
}
