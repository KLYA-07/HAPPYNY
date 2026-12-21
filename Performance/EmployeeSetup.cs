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
    /// <summary>
    /// Форма для ввода данных нового сотрудника.
    /// </summary>
    public partial class EmployeeSetup : Form
    {
        /// <summary>
        /// Имя сотрудника.
        /// </summary>
        public string EmployeeName;

        /// <summary>
        /// Базовая зарплата сотрудника.
        /// </summary>
        public double BaseSalary;

        /// <summary>
        /// Должность сотрудника.
        /// </summary>
        public Position Position;

        /// <summary>
        /// Банковский сервис сотрудника.
        /// </summary>
        public IBankService BankService;

        /// <summary>
        /// Список доступных должностей.
        /// </summary>
        private IReadOnlyList<Position> availablePositions;

        /// <summary>
        /// Список доступных банковских сервисов.
        /// </summary>
        private IReadOnlyList<IBankService> availableBanks;

        /// <summary>
        /// Создаёт форму ввода данных сотрудника с начальными значениями и списками выбора.
        /// </summary>
        /// <param name="formTitle">Заголовок формы.</param>
        /// <param name="name">Начальное имя сотрудника.</param>
        /// <param name="salary">Начальная зарплата сотрудника.</param>
        /// <param name="service">Начальный банковский сервис.</param>
        /// <param name="availablePositions">Список доступных должностей.</param>
        /// <param name="availableBanks">Список доступных банковских сервисов.</param>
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

            foreach (var position in availablePositions)
            {
                PositionEmployee.Items.Add(position.Name);
            }
            PositionEmployee.SelectedIndex = 0;
        }

        /// <summary>
        /// Обрабатывает подтверждение ввода данных сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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