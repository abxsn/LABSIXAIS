namespace LABSIXAIS
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.addEmployee = new System.Windows.Forms.Button();
            this.Specializations = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CertificateOrDegree = new System.Windows.Forms.CheckedListBox();
            this.CertificateTitle = new System.Windows.Forms.ComboBox();
            this.CertificateYear = new System.Windows.Forms.ComboBox();
            this.DegreeYear = new System.Windows.Forms.ComboBox();
            this.EmployeeName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.BankName = new System.Windows.Forms.ComboBox();
            this.Salary = new System.Windows.Forms.TextBox();
            this.DissertationName = new System.Windows.Forms.TextBox();
            this.DissertationAreaName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // addEmployee
            // 
            this.addEmployee.Location = new System.Drawing.Point(340, 375);
            this.addEmployee.Name = "addEmployee";
            this.addEmployee.Size = new System.Drawing.Size(120, 23);
            this.addEmployee.TabIndex = 2;
            this.addEmployee.Text = "Добавить";
            this.addEmployee.UseVisualStyleBackColor = true;
            this.addEmployee.Click += new System.EventHandler(this.addEmployee_Click);
            // 
            // Specializations
            // 
            this.Specializations.FormattingEnabled = true;
            this.Specializations.Items.AddRange(new object[] {
            "Менеджер",
            "Учёный",
            "Инженер"});
            this.Specializations.Location = new System.Drawing.Point(166, 224);
            this.Specializations.Name = "Specializations";
            this.Specializations.Size = new System.Drawing.Size(121, 21);
            this.Specializations.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(168, 190);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Профессия";
            // 
            // CertificateOrDegree
            // 
            this.CertificateOrDegree.FormattingEnabled = true;
            this.CertificateOrDegree.Items.AddRange(new object[] {
            "Диплом",
            "Степень"});
            this.CertificateOrDegree.Location = new System.Drawing.Point(139, 296);
            this.CertificateOrDegree.Name = "CertificateOrDegree";
            this.CertificateOrDegree.Size = new System.Drawing.Size(81, 34);
            this.CertificateOrDegree.TabIndex = 5;
            this.CertificateOrDegree.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.CertificateOrDegree_ItemCheck);
            // 
            // CertificateTitle
            // 
            this.CertificateTitle.FormattingEnabled = true;
            this.CertificateTitle.Items.AddRange(new object[] {
            "IELTS",
            "TOEFL",
            "Cambridge B1 Preliminary"});
            this.CertificateTitle.Location = new System.Drawing.Point(257, 296);
            this.CertificateTitle.Name = "CertificateTitle";
            this.CertificateTitle.Size = new System.Drawing.Size(121, 21);
            this.CertificateTitle.TabIndex = 7;
            this.CertificateTitle.Visible = false;
            // 
            // CertificateYear
            // 
            this.CertificateYear.FormattingEnabled = true;
            this.CertificateYear.Items.AddRange(new object[] {
            "2008",
            "2009",
            "2010",
            "2011",
            "2012",
            "2013",
            "2014",
            "2015",
            "2016",
            "2017",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026"});
            this.CertificateYear.Location = new System.Drawing.Point(401, 296);
            this.CertificateYear.Name = "CertificateYear";
            this.CertificateYear.Size = new System.Drawing.Size(121, 21);
            this.CertificateYear.TabIndex = 7;
            this.CertificateYear.Visible = false;
            // 
            // DegreeYear
            // 
            this.DegreeYear.FormattingEnabled = true;
            this.DegreeYear.Items.AddRange(new object[] {
            "2008",
            "2009",
            "2010",
            "2011",
            "2012",
            "2013",
            "2014",
            "2015",
            "2016",
            "2017",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026"});
            this.DegreeYear.Location = new System.Drawing.Point(538, 323);
            this.DegreeYear.Name = "DegreeYear";
            this.DegreeYear.Size = new System.Drawing.Size(121, 21);
            this.DegreeYear.TabIndex = 7;
            this.DegreeYear.Visible = false;
            // 
            // EmployeeName
            // 
            this.EmployeeName.Location = new System.Drawing.Point(166, 130);
            this.EmployeeName.Name = "EmployeeName";
            this.EmployeeName.Size = new System.Drawing.Size(100, 20);
            this.EmployeeName.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(168, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Имя";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(336, 190);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Банк";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(336, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Зарплата";
            // 
            // BankName
            // 
            this.BankName.FormattingEnabled = true;
            this.BankName.Items.AddRange(new object[] {
            "Газпромбанк",
            "Сбербанк"});
            this.BankName.Location = new System.Drawing.Point(339, 224);
            this.BankName.Name = "BankName";
            this.BankName.Size = new System.Drawing.Size(121, 21);
            this.BankName.TabIndex = 3;
            // 
            // Salary
            // 
            this.Salary.Location = new System.Drawing.Point(339, 130);
            this.Salary.Name = "Salary";
            this.Salary.Size = new System.Drawing.Size(100, 20);
            this.Salary.TabIndex = 8;
            // 
            // DissertationName
            // 
            this.DissertationName.Location = new System.Drawing.Point(257, 324);
            this.DissertationName.Name = "DissertationName";
            this.DissertationName.Size = new System.Drawing.Size(100, 20);
            this.DissertationName.TabIndex = 8;
            // 
            // DissertationAreaName
            // 
            this.DissertationAreaName.Location = new System.Drawing.Point(401, 323);
            this.DissertationAreaName.Name = "DissertationAreaName";
            this.DissertationAreaName.Size = new System.Drawing.Size(100, 20);
            this.DissertationAreaName.TabIndex = 8;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DissertationAreaName);
            this.Controls.Add(this.DissertationName);
            this.Controls.Add(this.Salary);
            this.Controls.Add(this.EmployeeName);
            this.Controls.Add(this.DegreeYear);
            this.Controls.Add(this.CertificateYear);
            this.Controls.Add(this.CertificateTitle);
            this.Controls.Add(this.CertificateOrDegree);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BankName);
            this.Controls.Add(this.Specializations);
            this.Controls.Add(this.addEmployee);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button addEmployee;
        private System.Windows.Forms.ComboBox Specializations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox CertificateOrDegree;
        private System.Windows.Forms.ComboBox CertificateTitle;
        private System.Windows.Forms.ComboBox CertificateYear;
        private System.Windows.Forms.ComboBox DegreeYear;
        private System.Windows.Forms.TextBox EmployeeName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox BankName;
        private System.Windows.Forms.TextBox Salary;
        private System.Windows.Forms.TextBox DissertationName;
        private System.Windows.Forms.TextBox DissertationAreaName;
    }
}