using Tyuiu.KotlovaEA.Sprint6.Task5.V13.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task5.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();

            File.WriteAllLines(tempPath, new string[] { "-13", "11,49", "-9,82" });

            double[] res = ds.LoadFromDataFile(tempPath);

            Assert.AreEqual(2, res.Length);
            Assert.AreEqual(-13, res[0]);
            Assert.AreEqual(-9.82, res[1]);
        }
    }
}
