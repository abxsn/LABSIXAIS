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
    public partial class EditForm : Form
    {
        List<Employee> employees;
        public EditForm(List<Employee> employees)
        {
            InitializeComponent();
            BankName.SelectedItem = BankName.Items[0];
            this.employees = employees;
            EmployeesName.DataSource = employees;
            EmployeesName.DisplayMember = "Name";
            FillList();
        }
        IBankService GetSpecificBankService()
        {
            switch (BankName.Text)
            {
                case "Газпромбанк":
                    {
                        return new Gazprombank();
                    }
                case "Сбербанк":
                    {
                        return new Sberbank();
                    }
            }
            return null;
        }
        void FillList()
        {
            list.Rows.Clear();
            foreach (Employee employee in employees)
            {
                if (!(employee is AcademicDegree) && !(employee is IntermediateEnglishCertificate))
                {
                    list.Rows.Add(employee.Name, employee.GetInfo(), employee.BaseSalary, employee.BankService.Name, employee.CalculateSalary());
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (EmployeesName.SelectedItem is Employee a)
            {
                a.BankService = GetSpecificBankService();
                FillList();
            }
        }
    }
}
