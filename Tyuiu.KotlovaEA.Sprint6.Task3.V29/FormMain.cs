using Tyuiu.KotlovaEA.Sprint6.Task3.V29.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task3.V29
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDone_KEA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5]
            {
                { -2, -13, -15, -9, -17 },
                { 13, -20, -15, 27, 18 },
                { -12, -1, -20, 13, 0 },
                { 15, 32, 18, -12, -18 },
                { 16, 5, 3, -5, -8 }
            };

            matrix = ds.Calculate(matrix);

            dataGridViewResult_KEA.Columns.Clear();
            dataGridViewResult_KEA.Rows.Clear();

            for (int j = 0; j < 5; j++)
            {
                dataGridViewResult_KEA.Columns.Add("Col" + j, "");
            }

            for (int i = 0; i < 5; i++)
            {
                dataGridViewResult_KEA.Rows.Add();
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewResult_KEA.Rows[i].Cells[j].Value = matrix[i, j];
                }
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #3 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }
    }
}