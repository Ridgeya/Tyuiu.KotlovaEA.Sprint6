using Tyuiu.KotlovaEA.Sprint6.Task5.V13.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task5.V13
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
            try
            {
                string path = @"C:\DataSprint6\InPutDataFileTask5V13.txt";

                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл не найден по пути: " + path, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] result = ds.LoadFromDataFile(path);

                dataGridViewResult_KEA.Rows.Clear();
                chartResult_KEA.Series[0].Points.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    dataGridViewResult_KEA.Rows.Add(i + 1, result[i]);

                    chartResult_KEA.Series[0].Points.AddXY(i + 1, result[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #5 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }
    }
}