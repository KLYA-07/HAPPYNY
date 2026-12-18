using Employment;
using Employment.BankServices;

namespace Performance
{
    public partial class MainForm : Form
    {
        private EmploymentFacade employmentFacade;
        private List<Employee> employees;
        private Employee selectedEmployee;
        public MainForm()
        {
            InitializeComponent();
            employees = new List<Employee>();
            employmentFacade = new EmploymentFacade();

            foreach (var service in employmentFacade.GetBankServices())
            {
                AllBanks.Items.Add(service.Name);
            }
        }
        private string EmployeeFormat(Employee emp)
        {
            return $"{emp.Name} (БАНК: {emp.BankService.Name}, ЗП: {emp.CaculateSalary()})";
        }

        private void UpdateInfo()
        {
            EmployeeInfo.Text = selectedEmployee.GetInfo().Replace("\n", Environment.NewLine);
        }

        private void AllEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (AllEmployees.SelectedIndex >= 0)
            {
                selectedEmployee = employees[AllEmployees.SelectedIndex];
                AllBanks.SelectedItem = selectedEmployee.BankService.Name;

                UpdateInfo();
            }
            else
            {
                selectedEmployee = null;
                AllBanks.SelectedIndex = -1;

                EmployeeInfo.Text = string.Empty;
            }
        }

        private void AddEmployeeB_Click(object sender, EventArgs e)
        {
            EmployeeSetup addEmp = new EmployeeSetup("Новый сотрудник", "Сергей", 15000, employmentFacade.GetBankServices()[0], employmentFacade.GetPositions(), employmentFacade.GetBankServices());
            DialogResult result = addEmp.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                Employee emp = employmentFacade.CreateEmployee(addEmp.Position.type, addEmp.Name, addEmp.BaseSalary, addEmp.BankService);
                employees.Add(emp);
                AllEmployees.Items.Add(EmployeeFormat(emp));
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

        private void AddEngDecB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                EngSertificateSetup ESS = new EngSertificateSetup("Добавить сертификат", "Сертификат Лондонского общества любителей бульдогов", 1900);
                DialogResult result = ESS.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    selectedEmployee = employmentFacade.AddEnglishSertificate(selectedEmployee, ESS.ExaminationTitle, ESS.YearOfSertificate);
                    employees[AllEmployees.SelectedIndex] = selectedEmployee;

                    UpdateInfo();
                }
            }
        }

        private void AddAcademicDecB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                AcademicDegreeSetup ADS = new AcademicDegreeSetup("Добавить докторскую колбасу", "Смешарики как самое смелое и прекрасное высказывание на все времена", 2007, "Культурология");
                DialogResult result = ADS.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    selectedEmployee = employmentFacade.AddAcademicDegree(selectedEmployee, ADS.DissertationTitle, ADS.Year, ADS.ScienceArea);
                    employees[AllEmployees.SelectedIndex] = selectedEmployee;

                    UpdateInfo();
                }
            }
        }

        private void ChangeBankB_Click(object sender, EventArgs e)
        {
            if(selectedEmployee != null)
            {
                IBankService selectedBankService = employmentFacade.GetBankServices()[AllBanks.SelectedIndex];
                employmentFacade.ChangeBankService(selectedEmployee, selectedBankService);

                AllEmployees.Items[AllEmployees.SelectedIndex] = EmployeeFormat(selectedEmployee);
            }
        }
    }
}
