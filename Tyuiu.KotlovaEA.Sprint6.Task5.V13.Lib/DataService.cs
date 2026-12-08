using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task5.V13.Lib
{
    public class DataService : ISprint6Task5V13
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            List<double> resultList = new List<double>();

            foreach (string line in lines)
            {
                string cleanLine = line.Replace(',', '.');

                if (double.TryParse(cleanLine, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
                {
                    if (num < 10)
                    {
                        num = Math.Round(num, 3);
                        resultList.Add(num);
                    }
                }
            }

            return resultList.ToArray();
        }
    }
}