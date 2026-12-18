namespace Performance
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AllEmployees = new ListBox();
            AddEmployeeB = new Button();
            DeleteEmployeeB = new Button();
            ReadEmployeeB = new Button();
            ChangeEmployeeB = new Button();
            AddEngDecB = new Button();
            AddAcademicDecB = new Button();
            EmployeeType = new ComboBox();
            SuspendLayout();
            // 
            // AllEmployees
            // 
            AllEmployees.FormattingEnabled = true;
            AllEmployees.Location = new Point(15, 15);
            AllEmployees.Margin = new Padding(4);
            AllEmployees.Name = "AllEmployees";
            AllEmployees.Size = new Size(726, 304);
            AllEmployees.TabIndex = 0;
            AllEmployees.SelectedIndexChanged += AllEmployees_SelectedIndexChanged;
            // 
            // AddEmployeeB
            // 
            AddEmployeeB.Location = new Point(12, 326);
            AddEmployeeB.Name = "AddEmployeeB";
            AddEmployeeB.Size = new Size(180, 76);
            AddEmployeeB.TabIndex = 1;
            AddEmployeeB.Text = "Добавить";
            AddEmployeeB.UseVisualStyleBackColor = true;
            AddEmployeeB.Click += AddEmployeeB_Click;
            // 
            // DeleteEmployeeB
            // 
            DeleteEmployeeB.Location = new Point(382, 326);
            DeleteEmployeeB.Name = "DeleteEmployeeB";
            DeleteEmployeeB.Size = new Size(177, 76);
            DeleteEmployeeB.TabIndex = 2;
            DeleteEmployeeB.Text = "Удалить";
            DeleteEmployeeB.UseVisualStyleBackColor = true;
            DeleteEmployeeB.Click += DeleteEmployeeB_Click;
            // 
            // ReadEmployeeB
            // 
            ReadEmployeeB.Location = new Point(565, 326);
            ReadEmployeeB.Name = "ReadEmployeeB";
            ReadEmployeeB.Size = new Size(177, 76);
            ReadEmployeeB.TabIndex = 3;
            ReadEmployeeB.Text = "Инфа";
            ReadEmployeeB.UseVisualStyleBackColor = true;
            ReadEmployeeB.Click += ReadEmployeeB_Click;
            // 
            // ChangeEmployeeB
            // 
            ChangeEmployeeB.Location = new Point(748, 326);
            ChangeEmployeeB.Name = "ChangeEmployeeB";
            ChangeEmployeeB.Size = new Size(177, 76);
            ChangeEmployeeB.TabIndex = 4;
            ChangeEmployeeB.Text = "Изменить";
            ChangeEmployeeB.UseVisualStyleBackColor = true;
            ChangeEmployeeB.Click += ChangeEmployeeB_Click;
            // 
            // AddEngDecB
            // 
            AddEngDecB.Location = new Point(748, 15);
            AddEngDecB.Name = "AddEngDecB";
            AddEngDecB.Size = new Size(177, 76);
            AddEngDecB.TabIndex = 5;
            AddEngDecB.Text = "Добавить сертификат Англ.";
            AddEngDecB.UseVisualStyleBackColor = true;
            AddEngDecB.Click += AddEngDecB_Click;
            // 
            // AddAcademicDecB
            // 
            AddAcademicDecB.Location = new Point(748, 97);
            AddAcademicDecB.Name = "AddAcademicDecB";
            AddAcademicDecB.Size = new Size(177, 76);
            AddAcademicDecB.TabIndex = 6;
            AddAcademicDecB.Text = "Добавить ученую степень";
            AddAcademicDecB.UseVisualStyleBackColor = true;
            AddAcademicDecB.Click += AddAcademicDecB_Click;
            // 
            // EmployeeType
            // 
            EmployeeType.FormattingEnabled = true;
            EmployeeType.Location = new Point(198, 349);
            EmployeeType.Name = "EmployeeType";
            EmployeeType.Size = new Size(178, 33);
            EmployeeType.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(939, 405);
            Controls.Add(EmployeeType);
            Controls.Add(AddAcademicDecB);
            Controls.Add(AddEngDecB);
            Controls.Add(ChangeEmployeeB);
            Controls.Add(ReadEmployeeB);
            Controls.Add(DeleteEmployeeB);
            Controls.Add(AddEmployeeB);
            Controls.Add(AllEmployees);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private ListBox AllEmployees;
        private Button AddEmployeeB;
        private Button DeleteEmployeeB;
        private Button ReadEmployeeB;
        private Button ChangeEmployeeB;
        private Button AddEngDecB;
        private Button AddAcademicDecB;
        private ComboBox EmployeeType;
    }
}
