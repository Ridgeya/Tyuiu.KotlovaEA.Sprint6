using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task1.V25.Lib
{
    public class DataService : ISprint6Task1V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                double denominator = Math.Sin(x) - 2;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (5 * x + 2.5) / denominator + 2;
                    y = Math.Round(y, 2);
                }

                result[index] = y;
                index++;
            }

            return result;
        }
    }
}
