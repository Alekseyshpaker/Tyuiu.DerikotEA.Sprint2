using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DerikotEA.Sprint2.Task7.V4.Lib
{
    public class DataService : ISprint2Task7V4
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            double r2 = Math.Pow(x, 2) + Math.Pow(y, 2);
            if ((y >= 0) && (r2 <= 1) && (r2 >= Math.Pow(0.3, 2)))
            {
                return true;
            }
            return false;
        }
    }
}
