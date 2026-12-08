using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task3.V29.Lib
{
    public class DataService : ISprint6Task3V29
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[] lastColumn = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                lastColumn[i] = matrix[i, cols - 1];
            }

            Array.Sort(lastColumn);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, cols - 1] = lastColumn[i];
            }

            return matrix;
        }
    }
}
