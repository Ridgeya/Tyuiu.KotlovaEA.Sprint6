using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task0.V18.Lib
{
    public class DataService : ISprint6Task0V18
    {
        public double Calculate(int x)
        {
            double numerator = Math.Pow(x, 3) - 8;
            double denominator = 2 * Math.Pow(x, 2);

            double result = numerator / denominator;

            return Math.Round(result, 3);
        }
    }
}
