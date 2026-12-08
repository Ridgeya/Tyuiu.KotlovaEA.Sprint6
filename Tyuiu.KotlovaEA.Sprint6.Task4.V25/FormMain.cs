using Tyuiu.KotlovaEA.Sprint6.Task4.V25.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task4.V25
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
                int startValue = Convert.ToInt32(textBoxStart_KEA.Text);
                int stopValue = Convert.ToInt32(textBoxStop_KEA.Text);

                double[] result = ds.GetMassFunction(startValue, stopValue);

                textBoxResult_KEA.Clear();
                chartResult_KEA.Series[0].Points.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    textBoxResult_KEA.AppendText($"X = {x} | F(X) = {result[i]}\r\n");

                    chartResult_KEA.Series[0].Points.AddXY(x, result[i]);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KEA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int startValue = Convert.ToInt32(textBoxStart_KEA.Text);
                int stopValue = Convert.ToInt32(textBoxStop_KEA.Text);

                string path = ds.SaveToFileTextData(startValue, stopValue);

                MessageBox.Show("Файл сохранен по пути:\n" + path, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #4 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }
    }
}
