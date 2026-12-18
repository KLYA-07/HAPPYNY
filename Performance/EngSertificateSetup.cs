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
    
    public partial class EngSertificateSetup : Form
    {
        public string SerName
        {
            get
            {
                return SertificateName.Text;
            }
        }
        public int SerYear { get
            {
                if(int.TryParse(SertificateYear.Text, out int result) && result>0 && result<=DateTime.Now.Year)
                {
                    return result;
                }
                else
                {
                    return 0;
                }
            } }
        public EngSertificateSetup(string title)
        {
            InitializeComponent();
            Text = title;

            SertificateName.Text = "Сертификат Лондонского общества любителей бульдогов";
            SertificateYear.Text = "1900";
        }
        private void ApplySertificate_Click(object sender, EventArgs e)
        {
            if (SertificateName.Text.Trim()=="")
            {
                MessageBox.Show("Введите название", "Внимание!");
                
            }
            else
            {
                if(SertificateYear.Text.Trim() != "")
                {
                    if (!int.TryParse(SertificateYear.Text, out int result) && result > 0 && result < DateTime.Now.Year)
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
