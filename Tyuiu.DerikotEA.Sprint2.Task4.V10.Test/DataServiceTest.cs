using Tyuiu.DerikotEA.Sprint2.Task4.V10.Lib;

namespace Tyuiu.DerikotEA.Sprint2.Task4.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();
            double x = 1;
            double y = 1;
            double res = ds.Calculate(x, y);
            Assert.AreEqual(3, res);
        }

        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();
            double x = 5;
            double y = 1;
            double res = ds.Calculate(x, y);
            Assert.AreEqual(50, res);
        }
    }
}
