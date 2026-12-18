using Employment;

namespace Performance
{
    public partial class Form1 : Form
    {
        private List<Employee> employees;
        private Employee selectedEmployee;
        public Form1()
        {
            InitializeComponent();
            employees = new List<Employee>();

            foreach (EmployeeType i in Enum.GetValues(typeof(EmployeeType)))
            {
                EmployeeType.Items.Add(i);
            }

            EmployeeType.SelectedIndex = 0;
        }
        private string EmployeeFormat(Employee emp)
        {
            return $"{emp.Name} ({emp.BankService.Name} - {emp.BaseSalary})";
        }

        private void AllEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (AllEmployees.SelectedIndex >= 0)
            {
                selectedEmployee = employees[AllEmployees.SelectedIndex];
            }
            else
            {
                selectedEmployee = null;
            }
        }

        private void AddEmployeeB_Click(object sender, EventArgs e)
        {
            if (Enum.TryParse<EmployeeType>(EmployeeType.SelectedItem.ToString(), out EmployeeType employeeType))
            {
                Employee emp = new Supervision().GetEmployee(employeeType);

                DialogResult rusult = new EmployeeSetup(emp, "Новый сотрудник").ShowDialog(this);
                if (rusult == DialogResult.OK)
                {
                    employees.Add(emp);
                    AllEmployees.Items.Add(EmployeeFormat(emp));
                }
            }
        }

        private void ChangeEmployeeB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {

                DialogResult rusult = new EmployeeSetup(selectedEmployee, "Корректировка данных").ShowDialog();
                if (rusult == DialogResult.OK)
                {
                    AllEmployees.Items[AllEmployees.SelectedIndex] = EmployeeFormat(selectedEmployee);
                }
            }
        }

        private void DeleteEmployeeB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                DialogResult rusult = MessageBox.Show("Вы уверены, что хотите удалить данного сотрудника?", "Внимание!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (rusult == DialogResult.Yes)
                {
                    AllEmployees.Items.RemoveAt(AllEmployees.SelectedIndex);
                    employees.Remove(selectedEmployee);
                }

            }
        }

        private void ReadEmployeeB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                DialogResult rusult = MessageBox.Show(selectedEmployee.GetInfo(), "Сведения");
            }
        }

        private void AddEngDecB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                EngSertificateSetup ESS = new EngSertificateSetup("Добавить сертификат");
                DialogResult result = ESS.ShowDialog(this);

                if (result == DialogResult.OK)
                {

                    selectedEmployee = new IntermediateEnglishSertificate(selectedEmployee, ESS.SerName, ESS.SerYear);
                    employees[AllEmployees.SelectedIndex] = selectedEmployee;
                }
            }
        }

        private void AddAcademicDecB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                AcademicDegreeSetup ADS = new AcademicDegreeSetup("Добавить докторскую колбасу");
                DialogResult result = ADS.ShowDialog(this);

                if (result == DialogResult.OK)
                {

                    selectedEmployee = new AcademicDegree(selectedEmployee, ADS.DeSpector, ADS.DeYear, ADS.DeTheme);
                    employees[AllEmployees.SelectedIndex] = selectedEmployee;
                }
            }
        }
    }
}
