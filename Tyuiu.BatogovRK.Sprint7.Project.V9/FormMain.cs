using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Tyuiu.BatogovRK.Sprint7.Project.V9.Lib;
namespace Tyuiu.BatogovRK.Sprint7.Project.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }
        DataService ds = new DataService();
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DataSet.csv");
        static string openFile;
        static int rows;
        static int columns;
        static string[,] matrix;

        private void buttonLoad_BRK_Click(object sender, EventArgs e)
        {
            try
            {

                openFileDialogMain_BRK.ShowDialog();
                openFile = openFileDialogMain_BRK.FileName;

                matrix = ds.LoadDataSet(openFile);
                rows = matrix.GetLength(0);
                columns = matrix.GetLength(1);
                dataGridViewBase_BRK.RowCount = rows + 1;
                dataGridViewBase_BRK.ColumnCount = columns;


                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewBase_BRK.Rows[i].Cells[j].Value = matrix[i, j];
                        dataGridViewBase_BRK.Rows[i].Cells[j].Selected = false;
                    }
                }

                dataGridViewBase_BRK.Columns[0].Width = 100;
                dataGridViewBase_BRK.Columns[1].Width = 150;
                dataGridViewBase_BRK.Columns[3].Width = 150;
                dataGridViewBase_BRK.Columns[5].Width = 200;
                buttonReset_BRK.Enabled = true;

            }
            catch
            {

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }



        private void openFileDialogMain_BRK_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void buttonSave_BRK_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialogMain_BRK.FileName = "OutPutFileTask7.csv";
                saveFileDialogMain_BRK.InitialDirectory = Directory.GetCurrentDirectory();

                if (saveFileDialogMain_BRK.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialogMain_BRK.FileName;

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }

                    int rows = dataGridViewBase_BRK.RowCount;
                    int columns = dataGridViewBase_BRK.ColumnCount;

                    StringBuilder strBuilder = new StringBuilder();

                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            strBuilder.Append(dataGridViewBase_BRK.Rows[i].Cells[j].Value);

                            if (j != columns - 1)
                            {
                                strBuilder.Append(";");
                            }
                        }

                        strBuilder.AppendLine();
                    }

                    File.WriteAllText(path, strBuilder.ToString(), Encoding.UTF8);

                    MessageBox.Show("Файл успешно сохранен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить файл. Ошибка: {ex.Message}", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearch_BRK_Click(object sender, EventArgs e)
        {
            dataGridViewBase_BRK.ClearSelection();
            if (textBoxSearch_BRK.Text == "")
            {
                MessageBox.Show("Введите критерий для поиска", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else
            {
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (matrix[i, j].ToLower().Contains(textBoxSearch_BRK.Text.ToLower()))
                        {
                            dataGridViewBase_BRK.Rows[i].Selected = true;
                        }
                    }
                }
            }
        }

        private void buttonLeft_BRK_Click(object sender, EventArgs e)
        {
            if (dataGridViewBase_BRK.HorizontalScrollingOffset >= 10)
            {
                dataGridViewBase_BRK.HorizontalScrollingOffset = dataGridViewBase_BRK.HorizontalScrollingOffset - 10;
            }
            else
            {
                dataGridViewBase_BRK.HorizontalScrollingOffset = 0;
            }
        }

        private void buttonRight_BRK_Click(object sender, EventArgs e)
        {
            {
                dataGridViewBase_BRK.HorizontalScrollingOffset = dataGridViewBase_BRK.HorizontalScrollingOffset + 10;
            }
        }

        private void buttonReset_BRK_Click(object sender, EventArgs e)
        {
            try
            {
                for (int v = 0; v < rows; v++)
                {
                    dataGridViewBase_BRK.Rows[v].Visible = true;
                }

                dataGridViewBase_BRK.Rows.Clear();
                matrix = ds.LoadDataSet(path);
                rows = matrix.GetLength(0);
                columns = matrix.GetLength(1);
                dataGridViewBase_BRK.RowCount = rows + 1;
                dataGridViewBase_BRK.ColumnCount = columns;


                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewBase_BRK.Rows[i].Cells[j].Value = matrix[i, j];
                        dataGridViewBase_BRK.Rows[i].Cells[j].Selected = false;
                    }
                }
                dataGridViewBase_BRK.Columns[0].Width = 100;
                dataGridViewBase_BRK.Columns[1].Width = 150;
                dataGridViewBase_BRK.Columns[3].Width = 150;
            }
            catch
            {

            }
        }

        private void dataGridViewBase_BRK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBoxLoad_Click(object sender, EventArgs e)
        {

        }

        private void buttonAbout_Click(object sender, EventArgs e)
        {
            FormName fa = new FormName();
            fa.ShowDialog();
        }

        private void panelUp_BRK_Paint(object sender, PaintEventArgs e)
        {

        }

        private void toolTip2_Popup(object sender, PopupEventArgs e)
        {

        }

        private void saveFileDialogMain_BRK_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
