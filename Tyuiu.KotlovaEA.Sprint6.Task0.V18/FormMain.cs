using Tyuiu.KotlovaEA.Sprint6.Task0.V18.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task0.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            // Заголовок окна с ФИО
            this.Text = "Спринт 6 | Задание 0 | Выполнил: Котлова Е.А. | АСОиУБ-26-1";
        }

        // Метод для кнопки "Выполнить"
        private void buttonDone_KEA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                // Берем значение x = 3 (по условию)
                int x = 3;
                // Записываем результат в TextBox
                textBoxResult_KEA.Text = Convert.ToString(ds.Calculate(x));
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для кнопки "?"
        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание #0 выполнил студент группы АСОиУБ-26-1 Котлова Елизавета Алексеевна", "Сообщение");
        }

        // Метод проверки ввода (чтобы можно было вводить только цифры)
        private void textBoxVarX_KEA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}