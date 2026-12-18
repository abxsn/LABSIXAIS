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
    public partial class Form2 : Form
    {
        List<Employee> employees {  get; set; }
        public Form2(List<Employee> employees)
        {
            InitializeComponent();
            this.employees = employees;
            DegreeYear.Hide();
            DissertationAreaName.Hide();
            DissertationName.Hide();
            CertificateTitle.Hide();
            CertificateYear.Hide();
            Specializations.SelectedItem = Specializations.Items[0];
            BankName.SelectedItem = BankName.Items[0];
            CertificateTitle.SelectedItem = CertificateTitle.Items[0];
            CertificateYear.SelectedItem = CertificateYear.Items[0];
            DegreeYear.SelectedItem = DegreeYear.Items[0];

        }

        private void addEmployee_Click(object sender, EventArgs e)
        {
            Employee employee = GetSpecificEmployee();
            employee.Name = EmployeeName.Text;
            employee.BankService = GetSpecificBankService();
            employee.BaseSalary = ConvertString(Salary.Text);
            employee.BankService = GetSpecificBankService();
            if(int.TryParse(Salary.Text, out int a) && !string.IsNullOrEmpty(Salary.Text))
            {
                if (CertificateOrDegree.CheckedItems.Contains("Диплом") && CertificateOrDegree.CheckedItems.Contains("Степень"))
                {
                    if (CheckDegreeFields() && CheckCertificateFields())
                    {
                        employees.Add(new AcademicDegree(employee, DissertationName.Text, ConvertString(DegreeYear.SelectedItem.ToString()), DissertationName.Text));
                        employees.Add(new IntermediateEnglishCertificate(employee, CertificateTitle.SelectedItem.ToString(), ConvertString(CertificateYear.SelectedItem.ToString())));
                        MessageBox.Show($"Добавлен {employee.Name}");
                    }
                    else
                    {
                        MessageBox.Show("Заполните некоторые поля");
                    }
                }
                else if (CertificateOrDegree.CheckedItems.Contains("Степень"))
                {
                    if (CheckDegreeFields())
                    {
                        employees.Add(new AcademicDegree(employee, DissertationName.Text, ConvertString(DegreeYear.SelectedItem.ToString()), DissertationAreaName.Text));
                        MessageBox.Show($"Добавлен {employee.Name}");
                    }
                    else
                    {
                        MessageBox.Show("Заполните некоторые поля для степени");
                    }
                }
                else if (CertificateOrDegree.CheckedItems.Contains("Диплом"))
                {
                    if (CheckCertificateFields())
                    {
                        employees.Add(new IntermediateEnglishCertificate(employee, CertificateTitle.SelectedItem.ToString(), ConvertString(CertificateYear.SelectedItem.ToString())));
                        MessageBox.Show($"Добавлен {employee.Name}");
                    }
                    else
                    {
                        MessageBox.Show("Заполните некоторые поля");
                    }
                }
                employees.Add(employee);
                MessageBox.Show("Добавлен сотрудник");
            }
            else
            {
                MessageBox.Show("Заполните зарплату верно");
            }
            

        }
        int ConvertString(string str)
        {
            int.TryParse(str, out int s);
            return s;
        }
        bool CheckDegreeFields()
        {
            if (!string.IsNullOrEmpty(DegreeYear.SelectedItem?.ToString()))
            {
                return true;
            }
            return false;
        }
        bool CheckCertificateFields()
        {
            if (!string.IsNullOrEmpty(CertificateYear.SelectedItem?.ToString()))
            {
                return true;
            }
            return false;
        }
        Employee GetSpecificEmployee()
        {
            switch(Specializations.Text)
            {
                case "Инженер":
                    {
                        return new Engineer();
                    }
                case "Менеджер":
                    {
                        return new Manager();
                    }
                case "Учёный":
                    {
                        return new Scientist();
                    }
            }
            return null;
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
        private void CertificateOrDegree_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.Index == 1)
            {
                if (e.NewValue == CheckState.Checked)
                {
                    DegreeYear.Show();
                    DissertationAreaName.Show();
                    DissertationName.Show();
                }
                else
                {
                    DegreeYear.Hide();
                    DissertationAreaName.Hide();
                    DissertationName.Hide();
                }
            }
            if (e.Index == 0)
            {
                if(e.NewValue == CheckState.Checked)
                {
                    CertificateTitle.Show();
                    CertificateYear.Show();
                }
                else
                {
                    CertificateTitle.Hide();
                    CertificateYear.Hide();
                }
            }
        }
    }
}
