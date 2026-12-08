using Tyuiu.KotlovaEA.Sprint6.Task2.V11.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task2.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(0, 0);

            Assert.AreEqual(1, res.Length);
            Assert.AreEqual(-0.3, res[0]);
        }
    }
}
