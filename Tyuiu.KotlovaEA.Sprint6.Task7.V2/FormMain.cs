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
        private void buttonDone_KEA_Click(object sender, EventArgs e)
        {
            if (currentMatrix == null)
            {
                MessageBox.Show("Сначала загрузите файл!");
                return;
            }

            DataService ds = new DataService();

            int[,] resultMatrix = ds.GetMatrix(openFileDialog1.FileName);

            dataGridViewOut_KEA.Columns.Clear();
            dataGridViewOut_KEA.Rows.Clear();

            int rows = resultMatrix.GetLength(0);
            int cols = resultMatrix.GetLength(1);

            for (int j = 0; j < cols; j++) dataGridViewOut_KEA.Columns.Add("", "");

            for (int i = 0; i < rows; i++)
            {
                dataGridViewOut_KEA.Rows.Add();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewOut_KEA.Rows[i].Cells[j].Value = resultMatrix[i, j];
                }
            }
        }
    }
}