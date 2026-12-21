using Employment;

namespace Performance
{
    /// <summary>
    /// Форма для ввода данных сертификата английского языка.
    /// </summary>
    public partial class EngSertificateSetup : Form
    {
        /// <summary>
        /// Наименование сертификата.
        /// </summary>
        public string ExaminationTitle;

        /// <summary>
        /// Год получения сертификата.
        /// </summary>
        public int YearOfSertificate;

        /// <summary>
        /// Создаёт форму ввода данных сертификата с начальными значениями.
        /// </summary>
        /// <param name="title">Заголовок формы.</param>
        /// <param name="examinationTitle">Начальное наименование сертификата.</param>
        /// <param name="yearOfSertificate">Начальный год получения сертификата.</param>
        public EngSertificateSetup(string title, string examinationTitle, int yearOfSertificate)
        {
            InitializeComponent();
            Text = title;

            SertificateName.Text = examinationTitle;
            SertificateYear.Text = yearOfSertificate.ToString();
        }

        /// <summary>
        /// Обрабатывает подтверждение ввода данных сертификата.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
        private void ApplySertificate_Click(object sender, EventArgs e)
        {
            ValidationResult result = InputValidation.ValidateText(SertificateName.Text, out string examinationTitle);
            if (result.IsValid)
            {
                result = InputValidation.ValidateInt(SertificateYear.Text, out int yearOfSertificate);
                if (result.IsValid)
                {
                    if (yearOfSertificate >= 1900 && yearOfSertificate <= DateTime.Now.Year)
                    {
                        ExaminationTitle = examinationTitle;
                        YearOfSertificate = yearOfSertificate;

                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show($"Год сертификата должен быть от 1900 до {DateTime.Now.Year}", "Ошибка валидации");
                    }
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