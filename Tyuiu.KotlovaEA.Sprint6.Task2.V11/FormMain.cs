using Tyuiu.KotlovaEA.Sprint6.Task2.V11.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task2.V11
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

                dataGridViewResult_KEA.Rows.Clear();
                chartResult_KEA.Series[0].Points.Clear();

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;

                    dataGridViewResult_KEA.Rows.Add(x, result[i]);

                    chartResult_KEA.Series[0].Points.AddXY(x, result[i]);
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #2 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }
    }
}
