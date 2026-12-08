using Tyuiu.KotlovaEA.Sprint6.Task3.V29.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task3.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[3, 3]
            {
                { 1, 2, 5 },
                { 4, 5, 1 },
                { 7, 8, 3 }
            };

            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(1, res[0, 2]);
            Assert.AreEqual(3, res[1, 2]);
            Assert.AreEqual(5, res[2, 2]);
        }
    }
}
