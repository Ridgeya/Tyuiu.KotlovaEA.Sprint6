using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task2.V11.Lib
{
    public class DataService : ISprint6Task2V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;
                double denominator = x + 1;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (Math.Cos(x) / denominator) - (Math.Cos(x) * 1.3) + (3 * x);
                    y = Math.Round(y, 2);
                }

                result[index] = y;
                index++;
            }

            return result;
        }
    }
}