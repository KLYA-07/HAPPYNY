using Employment;

namespace Performance
{
    
    public partial class EngSertificateSetup : Form
    {
        public string ExaminationTitle;
        public int YearOfSertificate;
        public EngSertificateSetup(string title, string examinationTitle, int yearOfSertificate)
        {
            InitializeComponent();
            Text = title;

            SertificateName.Text = examinationTitle;
            SertificateYear.Text = yearOfSertificate.ToString();
        }
        private void ApplySertificate_Click(object sender, EventArgs e)
        {
            ValidationResult result = InputValidation.ValidateText(SertificateName.Text, out string examinationTitle);
            if (result.IsValid)
            {
                result = InputValidation.ValidateInt(SertificateYear.Text, out int yearOfSertificate);
                if (result.IsValid)
                {
                    if(yearOfSertificate >= 1900 && yearOfSertificate <= DateTime.Now.Year)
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
