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
        public string DeSpector
        {
            get
            {
                return DegreeSpector.Text;
            }
        }
        public string DeTheme
        {
            get
            {
                return DegreeTheme.Text;
            }
        }
        public int DeYear
        {
            get
            {
                if (int.TryParse(DegreeYear.Text, out int result) && result > 0 && result <= DateTime.Now.Year)
                {
                    return result;
                }
                else
                {
                    return 0;
                }
            }
        }

        public AcademicDegreeSetup(string title)
        {
            InitializeComponent();
            Text = title;

            DegreeSpector.Text = "Культурология";
            DegreeTheme.Text = "Смешарики как самое смелое и прекрасное высказывание на все времена";
            DegreeYear.Text = "2007";
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            if (DegreeSpector.Text.Trim() == "")
            {
                MessageBox.Show("Введите область науки", "Внимание!");

            }
            else
            {
                if (DegreeTheme.Text.Trim() == "")
                {
                    MessageBox.Show("Введите тему дисертации", "Внимание!");
                }
                else
                {
                    if (DegreeYear.Text.Trim() != "")
                    {
                        if (!int.TryParse(DegreeYear.Text, out int result) && result > 0 && result < DateTime.Now.Year)
                        {
                            MessageBox.Show("Для года введите число.\nЭто также должен быть подлинный год.", "Внимание!");
                        }
                        else
                        {
                            DialogResult = DialogResult.OK;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Поле года не может быть пустым", "Внимание!");
                    }
                }
            }
        }
    }
}
