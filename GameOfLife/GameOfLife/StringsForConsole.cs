using System.Text;

namespace GameOfLife.Console
{
    public static class StringsForConsole
    {
        public static string[] CreateStringsOfCells(int[,] cellPopulation, int _height)
        {
            string[] stringsOfCells = new string[_height];
            for (int row = 0; row < cellPopulation.GetLength(0) - 1; row++)
            {
                var stringOfCells = new StringBuilder();
                for (int col = 0; col < cellPopulation.GetLength(1) - 1; col++)
                {
                    if (cellPopulation[row, col] == 1)
                    {
                        stringOfCells.Append('o');
                    }
                    else
                    {
                        stringOfCells.Append(' ');
                    }
                }
                stringsOfCells[row] = stringOfCells.ToString();
            }
            return stringsOfCells;
        }
    }
}