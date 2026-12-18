namespace Performance
{
    partial class EngSertificateSetup
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SertificateName = new TextBox();
            SertificateYear = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ApplySertificate = new Button();
            SuspendLayout();
            // 
            // SertificateName
            // 
            SertificateName.Location = new Point(12, 37);
            SertificateName.Name = "SertificateName";
            SertificateName.Size = new Size(776, 31);
            SertificateName.TabIndex = 0;
            // 
            // SertificateYear
            // 
            SertificateYear.Location = new Point(12, 99);
            SertificateYear.Name = "SertificateYear";
            SertificateYear.Size = new Size(150, 31);
            SertificateYear.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(196, 25);
            label1.TabIndex = 2;
            label1.Text = "Название сертификата";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(133, 25);
            label2.TabIndex = 3;
            label2.Text = "Год получения";
            // 
            // ApplySertificate
            // 
            ApplySertificate.Location = new Point(12, 136);
            ApplySertificate.Name = "ApplySertificate";
            ApplySertificate.Size = new Size(150, 34);
            ApplySertificate.TabIndex = 4;
            ApplySertificate.Text = "Подтвердить";
            ApplySertificate.UseVisualStyleBackColor = true;
            ApplySertificate.Click += ApplySertificate_Click;
            // 
            // EngSertificateSetup
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 182);
            Controls.Add(ApplySertificate);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(SertificateYear);
            Controls.Add(SertificateName);
            Name = "EngSertificateSetup";
            StartPosition = FormStartPosition.CenterParent;
            Text = "EngSertificateSetup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox SertificateName;
        private TextBox SertificateYear;
        private Label label1;
        private Label label2;
        private Button ApplySertificate;
    }
}