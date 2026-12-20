using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.DerikotEA.Sprint2.Task2.V26.Lib
{
    public class DataService : ISprint2Task2V26
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            if (((y == 3) && ((x >= 3 && x <= 5) || (x >= 9 && x <= 13))) ||
                ((y == 4) && ((x >= 3 && x <= 5) || (x >= 9 && x <= 10))) ||
                ((y >= 5 && y <= 7) && (x >= 3 && x <= 12)) ||
                ((y == 8) && (x >= 6 && x <= 12)) ||
                ((y >= 9 && y <= 10) && (x >= 6 && x <= 10)) ||
                ((y == 11) && (x >= 3 && x <= 10)) ||
                ((y >= 12 && y <= 13) && (x >= 9 && x <= 10)))
            {
                return true;
            }
            return false;
        }
    }
}
