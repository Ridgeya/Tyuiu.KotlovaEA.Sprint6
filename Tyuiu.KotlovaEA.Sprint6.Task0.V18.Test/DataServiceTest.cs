using Tyuiu.KotlovaEA.Sprint6.Task0.V18.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task0.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int x = 3;
            double res = ds.Calculate(x);
            double expected = 1.056;

            Assert.AreEqual(expected, res);
        }
    }
}
