namespace LABSIXAIS
{
    partial class EditForm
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
            this.list = new System.Windows.Forms.DataGridView();
            this.Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Speciality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BaseSalary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BankService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Salary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.BankName = new System.Windows.Forms.ComboBox();
            this.EmployeesName = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.list)).BeginInit();
            this.SuspendLayout();
            // 
            // list
            // 
            this.list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.list.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Name,
            this.Speciality,
            this.BaseSalary,
            this.BankService,
            this.Salary});
            this.list.Location = new System.Drawing.Point(118, 84);
            this.list.Name = "list";
            this.list.Size = new System.Drawing.Size(540, 192);
            this.list.TabIndex = 1;
            // 
            // Name
            // 
            this.Name.HeaderText = "Имя";
            this.Name.Name = "Name";
            // 
            // Speciality
            // 
            this.Speciality.HeaderText = "Профессия";
            this.Speciality.Name = "Speciality";
            // 
            // BaseSalary
            // 
            this.BaseSalary.HeaderText = "Зарплата до вычета ";
            this.BaseSalary.Name = "BaseSalary";
            // 
            // BankService
            // 
            this.BankService.HeaderText = "Обслуживающий банк";
            this.BankService.Name = "BankService";
            // 
            // Salary
            // 
            this.Salary.HeaderText = "Зарплата после вычета";
            this.Salary.Name = "Salary";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(391, 323);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Новый банк";
            // 
            // BankName
            // 
            this.BankName.FormattingEnabled = true;
            this.BankName.Items.AddRange(new object[] {
            "Газпромбанк",
            "Сбербанк"});
            this.BankName.Location = new System.Drawing.Point(394, 358);
            this.BankName.Name = "BankName";
            this.BankName.Size = new System.Drawing.Size(121, 21);
            this.BankName.TabIndex = 5;
            // 
            // EmployeesName
            // 
            this.EmployeesName.FormattingEnabled = true;
            this.EmployeesName.Items.AddRange(new object[] {
            "Газпромбанк",
            "Сбербанк"});
            this.EmployeesName.Location = new System.Drawing.Point(248, 358);
            this.EmployeesName.Name = "EmployeesName";
            this.EmployeesName.Size = new System.Drawing.Size(121, 21);
            this.EmployeesName.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(334, 413);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "Редачить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.EmployeesName);
            this.Controls.Add(this.BankName);
            this.Controls.Add(this.list);
            this.Text = "EditForm";
            ((System.ComponentModel.ISupportInitialize)(this.list)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView list;
        private System.Windows.Forms.DataGridViewTextBoxColumn Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Speciality;
        private System.Windows.Forms.DataGridViewTextBoxColumn BaseSalary;
        private System.Windows.Forms.DataGridViewTextBoxColumn BankService;
        private System.Windows.Forms.DataGridViewTextBoxColumn Salary;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox BankName;
        private System.Windows.Forms.ComboBox EmployeesName;
        private System.Windows.Forms.Button button1;
    }
}