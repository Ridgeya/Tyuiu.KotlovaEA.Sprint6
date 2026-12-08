using Tyuiu.KotlovaEA.Sprint6.Task6.V18.Lib;
namespace Tyuiu.KotlovaEA.Sprint6.Task6.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();

            File.WriteAllLines(tempPath, new string[] {
                "Строка без буквы",
                "Строка с буквой n тут",
                "Еще одна N заглавная",
                "Просто текст"
            });

            string res = ds.CollectTextFromFile(tempPath);

            Assert.IsTrue(res.Contains("Строка с буквой n тут"));
            Assert.IsTrue(res.Contains("Еще одна N заглавная"));
            Assert.IsFalse(res.Contains("Строка без буквы"));
        }
    }
}
