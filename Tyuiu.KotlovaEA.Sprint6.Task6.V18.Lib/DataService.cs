using System.Text;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.KotlovaEA.Sprint6.Task6.V18.Lib
{
    public class DataService : ISprint6Task6V18
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            StringBuilder sb = new StringBuilder();

            foreach (string line in lines)
            {
                string[] words = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    if (word.Contains("n"))
                    {
                        sb.Append(word + " ");
                    }
                }
            }

            return sb.ToString().Trim();
        }
    }
}
