namespace GameOfLife
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.Clear();

            var width = Console.WindowWidth;
            var height = Console.WindowHeight;
            string[] lifeCycle;

            GameBoard GameOfLifeGrid = new GameBoard(height, width);
            GameOfLifeGrid.Spark();

            var i = 0;
            while (i < 500)
            {
                lifeCycle = GameOfLifeGrid.CreateLifeCycle();
                for (var row = 0; row < lifeCycle.Length; row++)
                {
                    if (lifeCycle[row] is null)
                    {
                        continue;
                    }

                    Console.SetCursorPosition(0, row);
                    Console.Write(lifeCycle[row]);
                }
                Thread.Sleep(25);
                i++;
            }

        }
    }
}





//Any live cell with fewer than two live neighbours dies, as if by underpopulation.
//Any live cell with two or three live neighbours lives on to the next generation.
//Any live cell with more than three live neighbours dies, as if by overpopulation.
//Any dead cell with exactly three live neighbours becomes a live cell, as if by reproduction.