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
    public partial class Form1 : Form
    {
        List<Employee> employees = new List<Employee>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(employees);
            form2.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EmployeesList employeesList = new EmployeesList(employees);
            employeesList.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AchievementsList list = new AchievementsList(employees);
            list.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            EditForm list = new EditForm(employees);
            list.ShowDialog();
        }
    }
}
