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
            label4 = new Label();
            PositionEmployee = new ComboBox();
            SuspendLayout();
            // 
            // NameEmployee
            // 
            NameEmployee.Location = new Point(12, 103);
            NameEmployee.Name = "NameEmployee";
            NameEmployee.Size = new Size(609, 31);
            NameEmployee.TabIndex = 0;
            // 
            // SalaryEmployee
            // 
            SalaryEmployee.Location = new Point(12, 165);
            SalaryEmployee.Name = "SalaryEmployee";
            SalaryEmployee.Size = new Size(609, 31);
            SalaryEmployee.TabIndex = 1;
            // 
            // BankEmployee
            // 
            BankEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            BankEmployee.FormattingEnabled = true;
            BankEmployee.Location = new Point(12, 227);
            BankEmployee.Name = "BankEmployee";
            BankEmployee.Size = new Size(609, 33);
            BankEmployee.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 75);
            label1.Name = "label1";
            label1.Size = new Size(47, 25);
            label1.TabIndex = 3;
            label1.Text = "Имя";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 137);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 4;
            label2.Text = "Зарплата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 199);
            label3.Name = "label3";
            label3.Size = new Size(50, 25);
            label3.TabIndex = 5;
            label3.Text = "Банк";
            // 
            // Accept
            // 
            Accept.Location = new Point(12, 266);
            Accept.Name = "Accept";
            Accept.Size = new Size(609, 34);
            Accept.TabIndex = 6;
            Accept.Text = "Принять";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 13);
            label4.Name = "label4";
            label4.Size = new Size(102, 25);
            label4.TabIndex = 8;
            label4.Text = "Должность";
            // 
            // PositionEmployee
            // 
            PositionEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            PositionEmployee.FormattingEnabled = true;
            PositionEmployee.Location = new Point(12, 41);
            PositionEmployee.Name = "PositionEmployee";
            PositionEmployee.Size = new Size(609, 33);
            PositionEmployee.TabIndex = 9;
            // 
            // EmployeeSetup
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 317);
            Controls.Add(PositionEmployee);
            Controls.Add(label4);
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
        private Label label4;
        private ComboBox PositionEmployee;
    }
}