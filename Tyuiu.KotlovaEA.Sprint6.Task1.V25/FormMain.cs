using Tyuiu.KotlovaEA.Sprint6.Task1.V25.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task1.V25
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Text = "Спринт 6 | Задание 1 | Выполнила: Котлова Е.А. | АСОиУБ-26-1";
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

                textBoxResult_KEA.AppendText("  X  |  F(X)  \r\n");
                textBoxResult_KEA.AppendText("-----|--------\r\n");

                for (int i = 0; i < result.Length; i++)
                {
                    int x = startValue + i;
                    textBoxResult_KEA.AppendText($" {x,3} | {result[i],6} \r\n");
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #1 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }
    }
}
