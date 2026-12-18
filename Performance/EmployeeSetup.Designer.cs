namespace Performance
{
    partial class EmployeeSetup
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
            NameEmployee = new TextBox();
            SalaryEmployee = new TextBox();
            BankEmployee = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            Accept = new Button();
            SuspendLayout();
            // 
            // NameEmployee
            // 
            NameEmployee.Location = new Point(12, 37);
            NameEmployee.Name = "NameEmployee";
            NameEmployee.Size = new Size(609, 31);
            NameEmployee.TabIndex = 0;
            // 
            // SalaryEmployee
            // 
            SalaryEmployee.Location = new Point(12, 99);
            SalaryEmployee.Name = "SalaryEmployee";
            SalaryEmployee.Size = new Size(609, 31);
            SalaryEmployee.TabIndex = 1;
            // 
            // BankEmployee
            // 
            BankEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            BankEmployee.FormattingEnabled = true;
            BankEmployee.Location = new Point(12, 161);
            BankEmployee.Name = "BankEmployee";
            BankEmployee.Size = new Size(609, 33);
            BankEmployee.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(47, 25);
            label1.TabIndex = 3;
            label1.Text = "Имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 4;
            label2.Text = "Зарплата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 133);
            label3.Name = "label3";
            label3.Size = new Size(50, 25);
            label3.TabIndex = 5;
            label3.Text = "Банк";
            // 
            // Accept
            // 
            Accept.Location = new Point(12, 200);
            Accept.Name = "Accept";
            Accept.Size = new Size(609, 34);
            Accept.TabIndex = 6;
            Accept.Text = "Принять";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // EmployeeSetup
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 248);
            Controls.Add(Accept);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BankEmployee);
            Controls.Add(SalaryEmployee);
            Controls.Add(NameEmployee);
            Name = "EmployeeSetup";
            StartPosition = FormStartPosition.CenterParent;
            Text = "EmployeeSetup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox NameEmployee;
        private TextBox SalaryEmployee;
        private ComboBox BankEmployee;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button Accept;
    }
}