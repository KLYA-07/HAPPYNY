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
    /// <summary>
    /// Форма для ввода данных учёной степени.
    /// </summary>
    public partial class AcademicDegreeSetup : Form
    {
        /// <summary>
        /// Тема диссертационной работы.
        /// </summary>
        public string DissertationTitle;

        /// <summary>
        /// Год защиты диссертации.
        /// </summary>
        public int Year;

        /// <summary>
        /// Область наук.
        /// </summary>
        public string ScienceArea;

        /// <summary>
        /// Создаёт форму ввода данных учёной степени с начальными значениями.
        /// </summary>
        /// <param name="title">Заголовок формы.</param>
        /// <param name="dissertationTitle">Начальная тема диссертационной работы.</param>
        /// <param name="year">Начальный год защиты диссертации.</param>
        /// <param name="scienceArea">Начальная область наук.</param>
        public AcademicDegreeSetup(string title, string dissertationTitle, int year, string scienceArea)
        {
            InitializeComponent();
            Text = title;

            DegreeSpector.Text = scienceArea;
            DegreeTheme.Text = dissertationTitle;
            DegreeYear.Text = year.ToString();
        }

        /// <summary>
        /// Обрабатывает подтверждение ввода данных учёной степени.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Параметры события.</param>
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
                        if (year >= 1900 && year <= DateTime.Now.Year)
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