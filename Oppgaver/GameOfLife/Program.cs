using System.Text;

namespace GameOfLife
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            var width = Console.WindowWidth;
            var height = Console.WindowHeight;
            int[,] ints = new int[height, width];
            int[,] cytoFarmEvo = InitCytoGen(ints);
            while (true)
            {
                cytoFarmEvo = EvoCytoGen(cytoFarmEvo);
                WriteCytoFarm(cytoFarmEvo);
                Thread.Sleep(125);
                Console.Clear();
            }
        }

        static int[,] InitCytoGen(int[,] cytoFarm)
        {
            int[,] initCytoFarm = new int[cytoFarm.GetLength(0), cytoFarm.GetLength(1)];
            for (int row = 0; row < cytoFarm.GetLength(0) - 1; row++)
            {
                for (int col = 0; col < cytoFarm.GetLength(1) - 1; col++)
                {
                    if (row == 0 || row == cytoFarm.GetLength(0) - 1)
                    {
                        initCytoFarm[row, col] = 0;
                    }
                    else if (col == 0 || col == cytoFarm.GetLength(1) - 1)
                    {
                        initCytoFarm[row, col] = 0;
                    }
                    else
                    {
                        initCytoFarm[row, col] = GetRandomInt(0, 2);
                    }
                }
            }
            return initCytoFarm;
        }

        static int[,] EvoCytoGen(int[,] cytoFarm)
        {
            int[,] cytoFarmEvo = new int[cytoFarm.GetLength(0), cytoFarm.GetLength(1)];

            for (int row = 1; row < cytoFarm.GetLength(0) - 2; row++)
            {
                for (int col = 1; col < cytoFarm.GetLength(1) - 2; col++)
                {
                    cytoFarmEvo[row, col] = SpawnCytoGen(cytoFarm, row, col);
                }
            }
            return cytoFarmEvo;
        }

        static int SpawnCytoGen(int[,] cytoFarm, int row, int col)
        {
            int resident = cytoFarm[row, col];
            int neighbours = SniffNeighbours(cytoFarm, row, col);
            if (resident == 1 && neighbours > 1)
            {
                if (neighbours < 4)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
            else if (resident == 0 && neighbours == 3)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public static int SniffNeighbours(int[,] cytoFarm, int row, int col)
        {
            var count = 0;
            int[,] neighbours =
            {
                { cytoFarm[row-1, col-1], cytoFarm[row-1, col], cytoFarm[row-1, col+1] },
                { cytoFarm[row, col-1], 0, cytoFarm[row, col+1] },
                { cytoFarm[row+1, col-1], cytoFarm[row+1, col], cytoFarm[row + 1, col + 1] },
            };

            foreach (var cell in neighbours)
            {
                if (cell == 1) count++;
            }
            return count;
        }

        public static void WriteCytoFarm(int[,] cytoFarm)
        {
            for (int row = 0; row < cytoFarm.GetLength(0) - 1; row++)
            {
                var stringOfCytos = new StringBuilder();
                for (int col = 0; col < cytoFarm.GetLength(1) - 1; col++)
                {
                    if (cytoFarm[row, col] == 1)
                    {
                        stringOfCytos.Append('#');
                    }
                    else
                    {
                        stringOfCytos.Append(' ');
                    }
                }
                Console.WriteLine(stringOfCytos);
            }
        }

        public static int GetRandomInt(int lower, int upper)
        {
            var random = new Random();
            return random.Next(lower, upper);
        }
    }
}

//Any live cell with fewer than two live neighbours dies, as if by underpopulation.
//Any live cell with two or three live neighbours lives on to the next generation.
//Any live cell with more than three live neighbours dies, as if by overpopulation.
//Any dead cell with exactly three live neighbours becomes a live cell, as if by reproduction.