namespace Performance
{
    partial class MainForm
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
            AddEngDecB = new Button();
            AddAcademicDecB = new Button();
            EmployeeInfo = new TextBox();
            label1 = new Label();
            AllBanks = new ComboBox();
            ChangeBankB = new Button();
            SuspendLayout();
            // 
            // AllEmployees
            // 
            AllEmployees.FormattingEnabled = true;
            AllEmployees.Location = new Point(15, 15);
            AllEmployees.Margin = new Padding(4);
            AllEmployees.Name = "AllEmployees";
            AllEmployees.Size = new Size(360, 304);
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
            DeleteEmployeeB.Location = new Point(198, 326);
            DeleteEmployeeB.Name = "DeleteEmployeeB";
            DeleteEmployeeB.Size = new Size(177, 76);
            DeleteEmployeeB.TabIndex = 2;
            DeleteEmployeeB.Text = "Удалить";
            DeleteEmployeeB.UseVisualStyleBackColor = true;
            DeleteEmployeeB.Click += DeleteEmployeeB_Click;
            // 
            // AddEngDecB
            // 
            AddEngDecB.Location = new Point(198, 408);
            AddEngDecB.Name = "AddEngDecB";
            AddEngDecB.Size = new Size(177, 76);
            AddEngDecB.TabIndex = 5;
            AddEngDecB.Text = "Добавить сертификат Англ.";
            AddEngDecB.UseVisualStyleBackColor = true;
            AddEngDecB.Click += AddEngDecB_Click;
            // 
            // AddAcademicDecB
            // 
            AddAcademicDecB.Location = new Point(15, 408);
            AddAcademicDecB.Name = "AddAcademicDecB";
            AddAcademicDecB.Size = new Size(177, 76);
            AddAcademicDecB.TabIndex = 6;
            AddAcademicDecB.Text = "Добавить ученую степень";
            AddAcademicDecB.UseVisualStyleBackColor = true;
            AddAcademicDecB.Click += AddAcademicDecB_Click;
            // 
            // EmployeeInfo
            // 
            EmployeeInfo.BorderStyle = BorderStyle.FixedSingle;
            EmployeeInfo.Location = new Point(382, 43);
            EmployeeInfo.Multiline = true;
            EmployeeInfo.Name = "EmployeeInfo";
            EmployeeInfo.ReadOnly = true;
            EmployeeInfo.ScrollBars = ScrollBars.Vertical;
            EmployeeInfo.Size = new Size(519, 520);
            EmployeeInfo.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(382, 15);
            label1.Name = "label1";
            label1.Size = new Size(205, 25);
            label1.TabIndex = 8;
            label1.Text = "Сведения о сотруднике";
            // 
            // AllBanks
            // 
            AllBanks.DropDownStyle = ComboBoxStyle.DropDownList;
            AllBanks.FormattingEnabled = true;
            AllBanks.Location = new Point(15, 490);
            AllBanks.Name = "AllBanks";
            AllBanks.Size = new Size(360, 33);
            AllBanks.TabIndex = 9;
            // 
            // ChangeBankB
            // 
            ChangeBankB.Location = new Point(12, 529);
            ChangeBankB.Name = "ChangeBankB";
            ChangeBankB.Size = new Size(360, 34);
            ChangeBankB.TabIndex = 10;
            ChangeBankB.Text = "Изменить банк";
            ChangeBankB.UseVisualStyleBackColor = true;
            ChangeBankB.Click += ChangeBankB_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 599);
            Controls.Add(ChangeBankB);
            Controls.Add(AllBanks);
            Controls.Add(label1);
            Controls.Add(EmployeeInfo);
            Controls.Add(AddAcademicDecB);
            Controls.Add(AddEngDecB);
            Controls.Add(DeleteEmployeeB);
            Controls.Add(AddEmployeeB);
            Controls.Add(AllEmployees);
            Margin = new Padding(4);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox AllEmployees;
        private Button AddEmployeeB;
        private Button DeleteEmployeeB;
        private Button AddEngDecB;
        private Button AddAcademicDecB;
        private TextBox EmployeeInfo;
        private Label label1;
        private ComboBox AllBanks;
        private Button ChangeBankB;
    }
}
