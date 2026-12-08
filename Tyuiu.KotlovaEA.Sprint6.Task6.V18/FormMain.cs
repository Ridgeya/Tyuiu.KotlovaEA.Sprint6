using Tyuiu.KotlovaEA.Sprint6.Task6.V18.Lib;

namespace Tyuiu.KotlovaEA.Sprint6.Task6.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonOpenFile_KEA_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog1.Title = "Выберите файл для обработки";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;

                try
                {
                    textBoxIn_KEA.Lines = File.ReadAllLines(path);

                    DataService ds = new DataService();
                    string result = ds.CollectTextFromFile(path);

                    textBoxOut_KEA.Text = result;
                }
                catch
                {
                    MessageBox.Show("Ошибка при чтении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonHelp_KEA_Click(object sender, EventArgs e)
        {
            AboutBox1 aboutForm = new AboutBox1();

            // Открываем её в виде диалогового окна (программа подождет, пока вы её не закроете)
            aboutForm.ShowDialog();
        }
    }
}