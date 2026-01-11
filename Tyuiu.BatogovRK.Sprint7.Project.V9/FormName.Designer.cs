namespace Tyuiu.BatogovRK.Sprint7.Project.V9
{
    partial class FormName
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
            pictureI_BRK = new PictureBox();
            labelInfo = new Label();
            buttoOK_BRK = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureI_BRK).BeginInit();
            SuspendLayout();
            // 
            // pictureI_BRK
            // 
            pictureI_BRK.BackColor = SystemColors.GradientInactiveCaption;
            pictureI_BRK.Image = Properties.Resources.student1;
            pictureI_BRK.Location = new Point(-2, -2);
            pictureI_BRK.Margin = new Padding(4, 5, 4, 5);
            pictureI_BRK.Name = "pictureI_BRK";
            pictureI_BRK.Size = new Size(183, 298);
            pictureI_BRK.SizeMode = PictureBoxSizeMode.Zoom;
            pictureI_BRK.TabIndex = 0;
            pictureI_BRK.TabStop = false;
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(189, 9);
            labelInfo.Margin = new Padding(4, 0, 4, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(386, 125);
            labelInfo.TabIndex = 1;
            labelInfo.Text = "Разработчик: Батогов Роман Константинович\r\nГруппа: АСОиУб-25-1\r\n\r\nСпринт 7, Вариант 9\r\n\r\n";
            labelInfo.Click += labelInfo_Click;
            // 
            // buttoOK_BRK
            // 
            buttoOK_BRK.Location = new Point(518, 239);
            buttoOK_BRK.Margin = new Padding(4, 5, 4, 5);
            buttoOK_BRK.Name = "buttoOK_BRK";
            buttoOK_BRK.Size = new Size(107, 38);
            buttoOK_BRK.TabIndex = 2;
            buttoOK_BRK.Text = "Закрыть";
            buttoOK_BRK.UseVisualStyleBackColor = true;
            buttoOK_BRK.Click += buttoOK_BRK_Click;
            // 
            // FormName
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 291);
            Controls.Add(buttoOK_BRK);
            Controls.Add(labelInfo);
            Controls.Add(pictureI_BRK);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "FormName";
            Text = "Создатель";
            Load += FormName_Load;
            ((System.ComponentModel.ISupportInitialize)pictureI_BRK).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureI_BRK;
        private Label labelInfo;
        private Button buttoOK_BRK;
    }
}