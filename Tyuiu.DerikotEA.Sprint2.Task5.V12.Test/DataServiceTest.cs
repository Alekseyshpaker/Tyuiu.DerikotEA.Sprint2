using Tyuiu.DerikotEA.Sprint2.Task5.V12.Lib;

namespace Tyuiu.DerikotEA.Sprint2.Task5.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfPreviousDay()
        {
            DataService ds = new DataService();
            Assert.AreEqual("29.02.2024", ds.FindDateOfPreviousDay(2024, 3, 1));
            Assert.AreEqual("31.12.2023", ds.FindDateOfPreviousDay(2024, 1, 1));
            Assert.AreEqual("14.05.2024", ds.FindDateOfPreviousDay(2024, 5, 15));
        }
    }
}
