using Employment.BankServices;
using Employment.Decorators;

namespace Employment
{
    /// <summary>
    /// Фасад для работы с сотрудниками, их характеристиками и банковскими сервисами.
    /// </summary>
    public class EmploymentFacade
    {
        /// <summary>
        /// Возвращает список доступных должностей.
        /// </summary>
        /// <returns>Список доступных должностей.</returns>
        public IReadOnlyList<Position> GetPositions()
        {
            return EmployeeFactory.AvailablePositions;
        }

        /// <summary>
        /// Возвращает список доступных банковских сервисов.
        /// </summary>
        /// <returns>Список доступных банковских сервисов.</returns>
        public IReadOnlyList<IBankService> GetBankServices()
        {
            return BankServicesCatalog.AvailbaleBankServices;
        }

        /// <summary>
        /// Создаёт сотрудника с указанной должностью и данными.
        /// </summary>
        /// <param name="position">Должность сотрудника.</param>
        /// <param name="name">Имя сотрудника.</param>
        /// <param name="baseSalary">Базовая зарплата сотрудника.</param>
        /// <param name="bankService">Банковский сервис для расчёта зарплаты.</param>
        /// <returns>Созданный сотрудник.</returns>
        public Employee CreateEmployee(EmployeePosition position, string name, double baseSalary, IBankService bankService)
        {
            return EmployeeFactory.CreateEmployee(position, name, baseSalary, bankService);
        }

        /// <summary>
        /// Меняет банковский сервис сотрудника.
        /// </summary>
        /// <param name="employee">Сотрудник, для которого меняется банковский сервис.</param>
        /// <param name="bankService">Новый банковский сервис.</param>
        public void ChangeBankService(Employee employee, IBankService bankService)
        {
            employee.BankService = bankService;
        }

        /// <summary>
        /// Добавляет сотруднику сертификат английского языка.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется сертификат.</param>
        /// <param name="examinationTitle">Наименование сертификата.</param>
        /// <param name="yearOfSertificate">Год получения сертификата.</param>
        /// <returns>Сотрудник с добавленным сертификатом.</returns>
        public Employee AddEnglishSertificate(Employee employee, string examinationTitle, int yearOfSertificate)
        {
            return new IntermediateEnglishSertificate(employee, examinationTitle, yearOfSertificate);
        }

        /// <summary>
        /// Добавляет сотруднику учёную степень.
        /// </summary>
        /// <param name="employee">Сотрудник, которому добавляется учёная степень.</param>
        /// <param name="dissertationTitle">Тема диссертационной работы.</param>
        /// <param name="year">Год защиты диссертации.</param>
        /// <param name="scienceArea">Область наук.</param>
        /// <returns>Сотрудник с добавленной учёной степенью.</returns>
        public Employee AddAcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea)
        {
            return new AcademicDegree(employee, dissertationTitle, year, scienceArea);
        }
    }
}