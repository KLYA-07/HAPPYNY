using Employment;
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
        private Employee employee;
        public EmployeeSetup(Employee emp, string title)
        {
            InitializeComponent();
            employee = emp;
            NameEmployee.Text = emp.Name;
            SalaryEmployee.Text = emp.BaseSalary.ToString();
            foreach (BankType i in Enum.GetValues(typeof(BankType)))
            {
                BankEmployee.Items.Add(i.ToString());
            }

            BankEmployee.SelectedItem = employee.BankService.Name;
            Text = title;
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            if (NameEmployee.Text.Trim() != string.Empty && int.TryParse(SalaryEmployee.Text, out int salary))
            {
                employee.Name = NameEmployee.Text;
                employee.BaseSalary = salary;

                if (employee.BankService.Name != BankEmployee.SelectedItem.ToString())
                {
                    if(Enum.TryParse(BankEmployee.SelectedItem.ToString(), true, out BankType type))
                    {
                        employee.BankService = new Supervision().GetBank(type);
                    }
                }

                DialogResult = DialogResult.OK;
            }
        }

        
    }
}
