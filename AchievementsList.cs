using System;
using System.Collections;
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
    public partial class AchievementsList : Form
    {
        List<Employee> employees;
        public AchievementsList(List<Employee> employees)
        {
            InitializeComponent();
            this.employees = employees;
            FillList();
        }
        void FillList()
        {
            list.Rows.Clear();
            foreach (Employee employee in employees)
            {
                if ((employee is AcademicDegree) || (employee is IntermediateEnglishCertificate))
                {
                    if (employee is EmployeeDecorator dec)
                    {
                        list.Rows.Add(dec.Employee.Name, dec.GetInfo());
                    }
                }
            }
        }
    }
}
