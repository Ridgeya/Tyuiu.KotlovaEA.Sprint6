using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task4.V25.Lib
{
    public class DataService : ISprint6Task4V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {

                double y = Math.Cos(x) + (4.0 * x / 2.0) - (Math.Sin(x) * 3 * x);

                y = Math.Round(y, 2);

                result[index] = y;
                index++;
            }

            return result;
        }

        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V25.txt");

            double[] result = GetMassFunction(startValue, stopValue);

            string[] lines = new string[result.Length];
            for (int i = 0; i < result.Length; i++)
            {
                lines[i] = $"X = {startValue + i} | F(X) = {result[i]}";
            }

            File.WriteAllLines(path, lines);

            return path;
        }
    }
}