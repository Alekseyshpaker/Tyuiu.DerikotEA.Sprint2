using Tyuiu.DerikotEA.Sprint2.Task7.V4.Lib;

namespace Tyuiu.DerikotEA.Sprint2.Task7.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();

            Assert.AreEqual(true, ds.CheckDotInShadedArea(0.5, 0.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0.1, 0.1));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(0.5, -0.5));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1.5, 1.5));
        }
    }
}
