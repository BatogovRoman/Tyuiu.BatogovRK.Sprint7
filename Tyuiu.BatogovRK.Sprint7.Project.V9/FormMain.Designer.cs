namespace Tyuiu.BatogovRK.Sprint7.Project.V9
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelUp_BRK = new Panel();
            buttonAbout = new Button();
            buttonReset_BRK = new Button();
            buttonSave_BRK = new Button();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            buttonLoad_BRK = new Button();
            panelDown_BRK = new Panel();
            buttonRight_BRK = new Button();
            buttonLeft_BRK = new Button();
            textBoxSearch_BRK = new TextBox();
            buttonSearch_BRK = new Button();
            panelCenter_BRK = new Panel();
            groupBoxTex_BRK = new GroupBox();
            dataGridViewBase_BRK = new DataGridView();
            openFileDialogMain_BRK = new OpenFileDialog();
            saveFileDialogMain_BRK = new SaveFileDialog();
            toolTip1 = new ToolTip(components);
            panelUp_BRK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelDown_BRK.SuspendLayout();
            panelCenter_BRK.SuspendLayout();
            groupBoxTex_BRK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBase_BRK).BeginInit();
            SuspendLayout();
            // 
            // panelUp_BRK
            // 
            panelUp_BRK.BackColor = SystemColors.Window;
            panelUp_BRK.Controls.Add(buttonAbout);
            panelUp_BRK.Controls.Add(buttonReset_BRK);
            panelUp_BRK.Controls.Add(buttonSave_BRK);
            panelUp_BRK.Controls.Add(pictureBox2);
            panelUp_BRK.Controls.Add(pictureBox1);
            panelUp_BRK.Controls.Add(buttonLoad_BRK);
            panelUp_BRK.Dock = DockStyle.Top;
            panelUp_BRK.Location = new Point(0, 0);
            panelUp_BRK.Margin = new Padding(4, 5, 4, 5);
            panelUp_BRK.Name = "panelUp_BRK";
            panelUp_BRK.Size = new Size(1143, 184);
            panelUp_BRK.TabIndex = 0;
            panelUp_BRK.Paint += panelUp_BRK_Paint;
            // 
            // buttonAbout
            // 
            buttonAbout.Anchor = AnchorStyles.Right;
            buttonAbout.BackColor = SystemColors.ActiveCaption;
            buttonAbout.Image = Properties.Resources.info;
            buttonAbout.Location = new Point(913, 48);
            buttonAbout.Margin = new Padding(4, 5, 4, 5);
            buttonAbout.Name = "buttonAbout";
            buttonAbout.Size = new Size(205, 90);
            buttonAbout.TabIndex = 5;
            toolTip1.SetToolTip(buttonAbout, "Справка");
            buttonAbout.UseVisualStyleBackColor = false;
            buttonAbout.Click += buttonAbout_Click;
            // 
            // buttonReset_BRK
            // 
            buttonReset_BRK.AccessibleDescription = "";
            buttonReset_BRK.BackColor = Color.White;
            buttonReset_BRK.Enabled = false;
            buttonReset_BRK.ForeColor = SystemColors.ActiveBorder;
            buttonReset_BRK.Image = Properties.Resources.delete;
            buttonReset_BRK.Location = new Point(275, 56);
            buttonReset_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonReset_BRK.Name = "buttonReset_BRK";
            buttonReset_BRK.Size = new Size(217, 75);
            buttonReset_BRK.TabIndex = 4;
            toolTip1.SetToolTip(buttonReset_BRK, "Стереть значения");
            buttonReset_BRK.UseVisualStyleBackColor = false;
            buttonReset_BRK.Click += buttonReset_BRK_Click;
            // 
            // buttonSave_BRK
            // 
            buttonSave_BRK.BackColor = SystemColors.Window;
            buttonSave_BRK.Location = new Point(69, 110);
            buttonSave_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonSave_BRK.Name = "buttonSave_BRK";
            buttonSave_BRK.Size = new Size(160, 58);
            buttonSave_BRK.TabIndex = 3;
            buttonSave_BRK.Text = "Сохранить файл";
            toolTip1.SetToolTip(buttonSave_BRK, "Сохранить отредактированную таблицу\r\n");
            buttonSave_BRK.UseVisualStyleBackColor = false;
            buttonSave_BRK.Click += buttonSave_BRK_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.save;
            pictureBox2.InitialImage = Properties.Resources.save;
            pictureBox2.Location = new Point(4, 106);
            pictureBox2.Margin = new Padding(4, 5, 4, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(61, 62);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.Window;
            pictureBox1.Image = Properties.Resources.load;
            pictureBox1.InitialImage = Properties.Resources.load;
            pictureBox1.Location = new Point(4, 23);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(61, 61);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBoxLoad_Click;
            // 
            // buttonLoad_BRK
            // 
            buttonLoad_BRK.ForeColor = SystemColors.ActiveCaptionText;
            buttonLoad_BRK.Location = new Point(69, 26);
            buttonLoad_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonLoad_BRK.Name = "buttonLoad_BRK";
            buttonLoad_BRK.Size = new Size(160, 58);
            buttonLoad_BRK.TabIndex = 0;
            buttonLoad_BRK.Text = "Выбрать файл";
            toolTip1.SetToolTip(buttonLoad_BRK, "Выберите нужный файл для работы");
            buttonLoad_BRK.UseVisualStyleBackColor = true;
            buttonLoad_BRK.Click += buttonLoad_BRK_Click;
            // 
            // panelDown_BRK
            // 
            panelDown_BRK.BackColor = SystemColors.Window;
            panelDown_BRK.Controls.Add(buttonRight_BRK);
            panelDown_BRK.Controls.Add(buttonLeft_BRK);
            panelDown_BRK.Controls.Add(textBoxSearch_BRK);
            panelDown_BRK.Controls.Add(buttonSearch_BRK);
            panelDown_BRK.Dock = DockStyle.Bottom;
            panelDown_BRK.Location = new Point(0, 637);
            panelDown_BRK.Margin = new Padding(4, 5, 4, 5);
            panelDown_BRK.Name = "panelDown_BRK";
            panelDown_BRK.Size = new Size(1143, 113);
            panelDown_BRK.TabIndex = 1;
            // 
            // buttonRight_BRK
            // 
            buttonRight_BRK.Anchor = AnchorStyles.Right;
            buttonRight_BRK.BackColor = SystemColors.GradientInactiveCaption;
            buttonRight_BRK.Image = Properties.Resources.arrowright;
            buttonRight_BRK.Location = new Point(1032, 10);
            buttonRight_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonRight_BRK.Name = "buttonRight_BRK";
            buttonRight_BRK.Size = new Size(98, 89);
            buttonRight_BRK.TabIndex = 3;
            toolTip1.SetToolTip(buttonRight_BRK, "Пролистнуть вправо\r\n");
            buttonRight_BRK.UseVisualStyleBackColor = false;
            buttonRight_BRK.Click += buttonRight_BRK_Click;
            // 
            // buttonLeft_BRK
            // 
            buttonLeft_BRK.Anchor = AnchorStyles.Right;
            buttonLeft_BRK.BackColor = SystemColors.GradientInactiveCaption;
            buttonLeft_BRK.Image = Properties.Resources.arrow;
            buttonLeft_BRK.Location = new Point(925, 10);
            buttonLeft_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonLeft_BRK.Name = "buttonLeft_BRK";
            buttonLeft_BRK.Size = new Size(99, 89);
            buttonLeft_BRK.TabIndex = 2;
            toolTip1.SetToolTip(buttonLeft_BRK, "Пролистнуть влево\r\n");
            buttonLeft_BRK.UseVisualStyleBackColor = false;
            buttonLeft_BRK.Click += buttonLeft_BRK_Click;
            // 
            // textBoxSearch_BRK
            // 
            textBoxSearch_BRK.BackColor = SystemColors.GradientInactiveCaption;
            textBoxSearch_BRK.Location = new Point(166, 31);
            textBoxSearch_BRK.Margin = new Padding(4, 5, 4, 5);
            textBoxSearch_BRK.Multiline = true;
            textBoxSearch_BRK.Name = "textBoxSearch_BRK";
            textBoxSearch_BRK.Size = new Size(391, 53);
            textBoxSearch_BRK.TabIndex = 1;
            toolTip1.SetToolTip(textBoxSearch_BRK, "Введите нужно слово или значение\r\n");
            // 
            // buttonSearch_BRK
            // 
            buttonSearch_BRK.BackColor = SystemColors.GradientActiveCaption;
            buttonSearch_BRK.ForeColor = SystemColors.ControlText;
            buttonSearch_BRK.Location = new Point(4, 10);
            buttonSearch_BRK.Margin = new Padding(4, 5, 4, 5);
            buttonSearch_BRK.Name = "buttonSearch_BRK";
            buttonSearch_BRK.Size = new Size(141, 98);
            buttonSearch_BRK.TabIndex = 0;
            buttonSearch_BRK.Text = "Поиск";
            toolTip1.SetToolTip(buttonSearch_BRK, "Найти\r\n");
            buttonSearch_BRK.UseVisualStyleBackColor = false;
            buttonSearch_BRK.Click += buttonSearch_BRK_Click;
            // 
            // panelCenter_BRK
            // 
            panelCenter_BRK.BackColor = SystemColors.HighlightText;
            panelCenter_BRK.Controls.Add(groupBoxTex_BRK);
            panelCenter_BRK.Dock = DockStyle.Fill;
            panelCenter_BRK.Location = new Point(0, 184);
            panelCenter_BRK.Margin = new Padding(4, 5, 4, 5);
            panelCenter_BRK.Name = "panelCenter_BRK";
            panelCenter_BRK.Size = new Size(1143, 453);
            panelCenter_BRK.TabIndex = 2;
            // 
            // groupBoxTex_BRK
            // 
            groupBoxTex_BRK.BackColor = SystemColors.HighlightText;
            groupBoxTex_BRK.Controls.Add(dataGridViewBase_BRK);
            groupBoxTex_BRK.Dock = DockStyle.Fill;
            groupBoxTex_BRK.Location = new Point(0, 0);
            groupBoxTex_BRK.Margin = new Padding(4, 5, 4, 5);
            groupBoxTex_BRK.Name = "groupBoxTex_BRK";
            groupBoxTex_BRK.Padding = new Padding(4, 5, 4, 5);
            groupBoxTex_BRK.Size = new Size(1143, 453);
            groupBoxTex_BRK.TabIndex = 0;
            groupBoxTex_BRK.TabStop = false;
            groupBoxTex_BRK.Text = "Данные";
            // 
            // dataGridViewBase_BRK
            // 
            dataGridViewBase_BRK.BackgroundColor = SystemColors.GradientInactiveCaption;
            dataGridViewBase_BRK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBase_BRK.Dock = DockStyle.Fill;
            dataGridViewBase_BRK.Location = new Point(4, 29);
            dataGridViewBase_BRK.Margin = new Padding(4, 5, 4, 5);
            dataGridViewBase_BRK.Name = "dataGridViewBase_BRK";
            dataGridViewBase_BRK.RowHeadersWidth = 62;
            dataGridViewBase_BRK.Size = new Size(1135, 419);
            dataGridViewBase_BRK.TabIndex = 0;
            dataGridViewBase_BRK.CellContentClick += dataGridViewBase_BRK_CellContentClick;
            // 
            // openFileDialogMain_BRK
            // 
            openFileDialogMain_BRK.FileName = "openFileDialog1";
            openFileDialogMain_BRK.FileOk += openFileDialogMain_BRK_FileOk;
            // 
            // saveFileDialogMain_BRK
            // 
            saveFileDialogMain_BRK.FileOk += saveFileDialogMain_BRK_FileOk;
            // 
            // toolTip1
            // 
            toolTip1.Popup += toolTip1_Popup;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 750);
            Controls.Add(panelCenter_BRK);
            Controls.Add(panelDown_BRK);
            Controls.Add(panelUp_BRK);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FormMain";
            Text = "Видеотека";
            Load += FormMain_Load;
            panelUp_BRK.ResumeLayout(false);
            panelUp_BRK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelDown_BRK.ResumeLayout(false);
            panelDown_BRK.PerformLayout();
            panelCenter_BRK.ResumeLayout(false);
            groupBoxTex_BRK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBase_BRK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUp_BRK;
        private Panel panelDown_BRK;
        private Panel panelCenter_BRK;
        private GroupBox groupBoxTex_BRK;
        private DataGridView dataGridViewBase_BRK;
        private Button buttonLoad_BRK;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Button buttonSave_BRK;
        private OpenFileDialog openFileDialogMain_BRK;
        private Button buttonReset_BRK;
        private SaveFileDialog saveFileDialogMain_BRK;
        private Button buttonAbout;
        private Button buttonSearch_BRK;
        private TextBox textBoxSearch_BRK;
        private Button buttonRight_BRK;
        private Button buttonLeft_BRK;
        private ToolTip toolTip1;
    }
}
