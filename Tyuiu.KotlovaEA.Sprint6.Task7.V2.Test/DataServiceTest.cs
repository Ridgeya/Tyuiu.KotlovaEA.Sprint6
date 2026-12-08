using Tyuiu.KotlovaEA.Sprint6.Task7.V2.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task7.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName() + ".csv";
            File.WriteAllLines(tempPath, new string[] {
                "1,2,3",
                "4,5,6",
                "7,8,9"
            });

            int[,] matrix = ds.GetMatrix(tempPath);
            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(555, res[1, 0]);
            Assert.AreEqual(5, res[1, 1]);
            Assert.AreEqual(555, res[1, 2]);
        }
    }
}
