using Employment;
using Employment.BankServices;
using Employment.Decorators;

namespace Performance
{
    /// <summary>
    /// Главная форма приложения для управления сотрудниками.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Фасад для работы с сотрудниками.
        /// </summary>
        private EmploymentFacade employmentFacade;

        /// <summary>
        /// Список сотрудников.
        /// </summary>
        private List<Employee> employees;

        /// <summary>
        /// Выбранный сотрудник.
        /// </summary>
        private Employee selectedEmployee;

        /// <summary>
        /// Создаёт главную форму и заполняет список банковских сервисов.
        /// </summary>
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

        /// <summary>
        /// Формирует строку для отображения сотрудника в списке.
        /// </summary>
        /// <param name="emp">Сотрудник.</param>
        /// <returns>Строка с именем, банком и зарплатой сотрудника.</returns>
        private string EmployeeFormat(Employee emp)
        {
            return $"{emp.Name} (БАНК: {emp.BankService.Name}, ЗП: {emp.CaculateSalary()})";
        }

        /// <summary>
        /// Обновляет информацию о выбранном сотруднике в интерфейсе.
        /// </summary>
        private void UpdateInfo()
        {
            EmployeeInfo.Text = selectedEmployee.GetInfo().Replace("\n", Environment.NewLine);
        }

        /// <summary>
        /// Обрабатывает выбор сотрудника в списке.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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

        /// <summary>
        /// Обрабатывает добавление нового сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
        private void AddEmployeeB_Click(object sender, EventArgs e)
        {
            EmployeeSetup addEmp = new EmployeeSetup("Новый сотрудник", "Сергей", 15000, employmentFacade.GetBankServices()[0], employmentFacade.GetPositions(), employmentFacade.GetBankServices());
            DialogResult result = addEmp.ShowDialog(this);
            if (result == DialogResult.OK)
            {
                Employee emp = employmentFacade.CreateEmployee(addEmp.Position.Type, addEmp.Name, addEmp.BaseSalary, addEmp.BankService);
                employees.Add(emp);
                AllEmployees.Items.Add(EmployeeFormat(emp));
            }
        }

        /// <summary>
        /// Обрабатывает удаление выбранного сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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

        /// <summary>
        /// Обрабатывает добавление сертификата английского языка выбранному сотруднику.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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

        /// <summary>
        /// Обрабатывает добавление учёной степени выбранному сотруднику.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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

        /// <summary>
        /// Обрабатывает смену банковского сервиса выбранного сотрудника.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
        private void ChangeBankB_Click(object sender, EventArgs e)
        {
            if (selectedEmployee != null)
            {
                IBankService selectedBankService = employmentFacade.GetBankServices()[AllBanks.SelectedIndex];
                employmentFacade.ChangeBankService(selectedEmployee, selectedBankService);

                AllEmployees.Items[AllEmployees.SelectedIndex] = EmployeeFormat(selectedEmployee);
            }
        }
    }
}