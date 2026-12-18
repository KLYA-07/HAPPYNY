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
    public partial class AcademicDegreeSetup : Form
    {
        public string DissertationTitle;
        public int Year;
        public string ScienceArea;

        public AcademicDegreeSetup(string title, string dissertationTitle, int year, string scienceArea)
        {
            InitializeComponent();
            Text = title;

            DegreeSpector.Text = scienceArea;
            DegreeTheme.Text = dissertationTitle;
            DegreeYear.Text = year.ToString();
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            ValidationResult result = InputValidation.ValidateText(DegreeSpector.Text, out string scienceArea);
            if (result.IsValid)
            {
                result = InputValidation.ValidateText(DegreeTheme.Text, out string dissertationTitle);

                if (result.IsValid)
                {
                    result = InputValidation.ValidateInt(DegreeYear.Text, out int year);

                    if (result.IsValid)
                    {
                        if(year >= 1900 && year <= DateTime.Now.Year)
                        {
                            DissertationTitle = dissertationTitle;
                            Year = year;
                            ScienceArea = scienceArea;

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
            else
            {
                MessageBox.Show(result.Message, "Ошибка валидации");
            }
        }
    }
}
