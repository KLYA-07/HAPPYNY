namespace Performance
{
    partial class AcademicDegreeSetup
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
            DegreeSpector = new TextBox();
            DegreeTheme = new TextBox();
            DegreeYear = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ApplyButton = new Button();
            SuspendLayout();
            // 
            // DegreeSpector
            // 
            DegreeSpector.Location = new Point(12, 37);
            DegreeSpector.Name = "DegreeSpector";
            DegreeSpector.Size = new Size(776, 31);
            DegreeSpector.TabIndex = 0;
            // 
            // DegreeTheme
            // 
            DegreeTheme.Location = new Point(12, 99);
            DegreeTheme.Name = "DegreeTheme";
            DegreeTheme.Size = new Size(776, 31);
            DegreeTheme.TabIndex = 1;
            // 
            // DegreeYear
            // 
            DegreeYear.Location = new Point(12, 161);
            DegreeYear.Name = "DegreeYear";
            DegreeYear.Size = new Size(150, 31);
            DegreeYear.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 3;
            label1.Text = "Область науки";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(118, 25);
            label2.TabIndex = 4;
            label2.Text = "Тема работы";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 133);
            label3.Name = "label3";
            label3.Size = new Size(108, 25);
            label3.TabIndex = 5;
            label3.Text = "Год защиты";
            // 
            // ApplyButton
            // 
            ApplyButton.Location = new Point(12, 198);
            ApplyButton.Name = "ApplyButton";
            ApplyButton.Size = new Size(112, 34);
            ApplyButton.TabIndex = 6;
            ApplyButton.Text = "Принять";
            ApplyButton.UseVisualStyleBackColor = true;
            ApplyButton.Click += ApplyButton_Click;
            // 
            // AcademicDegreeSetup
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 244);
            Controls.Add(ApplyButton);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(DegreeYear);
            Controls.Add(DegreeTheme);
            Controls.Add(DegreeSpector);
            Name = "AcademicDegreeSetup";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AcademicDegreeSetup";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox DegreeSpector;
        private TextBox DegreeTheme;
        private TextBox DegreeYear;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button ApplyButton;
    }
}