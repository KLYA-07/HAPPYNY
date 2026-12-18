using Employment;
using Employment.BankServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Performance
{
    public partial class EmployeeSetup : Form
    {
        public string EmployeeName;
        public double BaseSalary;
        public Position Position;
        public IBankService BankService;
        private IReadOnlyList<Position> availablePositions;
        private IReadOnlyList<IBankService> availableBanks;
        public EmployeeSetup(string formTitle, string name, int salary, IBankService service, IReadOnlyList<Position> availablePositions, IReadOnlyList<IBankService> availableBanks)
        {
            InitializeComponent();
            this.availableBanks = availableBanks;
            this.availablePositions = availablePositions;

            NameEmployee.Text = name;
            SalaryEmployee.Text = salary.ToString();
            foreach (var bank in availableBanks)
            {
                BankEmployee.Items.Add(bank.Name);
            }

            BankEmployee.SelectedItem = service.Name;
            Text = formTitle;

            foreach(var position in availablePositions)
            {
                PositionEmployee.Items.Add(position.Name);
            }
            PositionEmployee.SelectedIndex = 0;
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            ValidationResult result = InputValidation.ValidateText(NameEmployee.Text, out string name);
            if (result.IsValid)
            {
                result = InputValidation.ValidateDouble(SalaryEmployee.Text, out double baseSalary);
                if (result.IsValid)
                {
                    Name = name;
                    BaseSalary = baseSalary;
                    Position = availablePositions[PositionEmployee.SelectedIndex];
                    BankService = availableBanks[BankEmployee.SelectedIndex];

                    DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show(result.Message, "Ошибка валидации");
                }
            }
            else
            {
                MessageBox.Show(result.Message, "Ошибка валидации");
            }
        }

        
    }
}
