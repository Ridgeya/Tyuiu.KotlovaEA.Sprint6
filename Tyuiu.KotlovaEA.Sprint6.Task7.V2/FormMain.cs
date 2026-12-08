using Tyuiu.KotlovaEA.Sprint6.Task7.V2;
using Tyuiu.KotlovaEA.Sprint6.Task7.V2.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task7.V2
{
    public partial class FormMain : Form
    {
        private int[,] currentMatrix;
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpenFile_KEA_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();
                    currentMatrix = ds.GetMatrix(openFileDialog1.FileName);

                    dataGridViewIn_KEA.Columns.Clear();
                    dataGridViewIn_KEA.Rows.Clear();

                    int rows = currentMatrix.GetLength(0);
                    int cols = currentMatrix.GetLength(1);

                    for (int j = 0; j < cols; j++) dataGridViewIn_KEA.Columns.Add("", "");

                    for (int i = 0; i < rows; i++)
                    {
                        dataGridViewIn_KEA.Rows.Add();
                        for (int j = 0; j < cols; j++)
                        {
                            dataGridViewIn_KEA.Rows[i].Cells[j].Value = currentMatrix[i, j];
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Ошибка чтения файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDone_KEA_Click(object sender, EventArgs e)
        {
            if (currentMatrix == null)
            {
                MessageBox.Show("Сначала загрузите файл!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dataGridViewOut_KEA.Columns.Clear();
            dataGridViewOut_KEA.Rows.Clear();

            int rows = currentMatrix.GetLength(0);
            int cols = currentMatrix.GetLength(1);

            for (int j = 0; j < cols; j++) dataGridViewOut_KEA.Columns.Add("", "");

            for (int i = 0; i < rows; i++)
            {
                dataGridViewOut_KEA.Rows.Add();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewOut_KEA.Rows[i].Cells[j].Value = currentMatrix[i, j];
                }
            }
        }

        private void buttonSaveFile_KEA_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog1.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = dataGridViewOut_KEA.Rows.Count;
                    int cols = dataGridViewOut_KEA.Columns.Count;

                    using (StreamWriter sw = new StreamWriter(saveFileDialog1.FileName))
                    {
                        for (int i = 0; i < rows; i++)
                        {
                            if (dataGridViewOut_KEA.Rows[i].Cells[0].Value == null) continue;

                            string[] line = new string[cols];
                            for (int j = 0; j < cols; j++)
                            {
                                line[j] = dataGridViewOut_KEA.Rows[i].Cells[j].Value.ToString();
                            }
                            sw.WriteLine(string.Join(",", line));
                        }
                    }
                    MessageBox.Show("Файл успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Ошибка при сохранении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            AboutBox1 aboutForm = new AboutBox1();
            aboutForm.ShowDialog();
        }
    }
}