using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task7.V2.Lib
{
    public class DataService : ISprint6Task7V2
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;

            char[] separators = new char[] { ',', ';' };

            int cols = lines[0].Split(separators).Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(separators);
                for (int j = 0; j < cols; j++)
                {

                    string val = values[j].Trim('"', ' ');

                    if (val == "") continue;

                    matrix[i, j] = Convert.ToInt32(val);
                }
            }
            return matrix;
        }

        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (rows > 1)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[1, j] % 2 == 0)
                    {
                        matrix[1, j] = 555;
                    }
                }
            }
            return matrix;
        }
    }
}