using System.Text;

namespace GameOfLife
{
    public class GameBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int[,] cellGeneration { get; private set; }

        public GameBoard(int height, int width)
        {
            Width = width < 10 ? 10 : width;
            Height = height < 10 ? 10 : height;
        }

        private int[,] PopulateBoard()
        {
            int[,] generationZero = new int[Height, Width];
            var random = new Random();

            for (int row = 0; row < Height - 1; row++)
            {
                for (int col = 0; col < Width - 1; col++)
                {
                    if (row == 0 || row == Height - 1)
                    {
                        generationZero[row, col] = 0;
                    }
                    else if (col == 0 || col == Width - 1)
                    {
                        generationZero[row, col] = 0;
                    }
                    else
                    {
                        generationZero[row, col] = random.Next(0, 2);
                    }
                }
            }
            return generationZero;
        }

        private int[,] EvolveCellPopulation(int[,] oldCellGeneration)
        {
            int[,] newCellGeneration = new int[oldCellGeneration.GetLength(0), oldCellGeneration.GetLength(1)];

            for (int row = 1; row < oldCellGeneration.GetLength(0) - 2; row++)
            {
                for (int col = 1; col < oldCellGeneration.GetLength(1) - 2; col++)
                {
                    newCellGeneration[row, col] = SpawnCellGeneration(oldCellGeneration, row, col);
                }
            }
            return newCellGeneration;
        }

        private int SpawnCellGeneration(int[,] cellPopulation, int row, int col)
        {
            int resident = cellPopulation[row, col];
            int neighbours = SniffNeighbours(cellPopulation, row, col);
            if (resident == 1 && neighbours > 1)
            {
                if (neighbours < 4) return 1;
                return 0;
            }
            else if (resident == 0 && neighbours == 3) return 1;
            return 0;
        }

        private int SniffNeighbours(int[,] cellPopulation, int row, int col)
        {
            var count = 0;
            int[,] neighbours =
            {
                { cellPopulation[row-1, col-1], cellPopulation[row-1, col], cellPopulation[row-1, col+1] },
                { cellPopulation[row, col-1], 0, cellPopulation[row, col+1] },
                { cellPopulation[row+1, col-1], cellPopulation[row+1, col], cellPopulation[row + 1, col + 1] },
            };

            foreach (var cell in neighbours)
            {
                if (cell == 1) count++;
            }
            return count;
        }

        private string[] CreateStringsOfCells(int[,] cellPopulation)
        {
            string[] stringsOfCells = new string[Height];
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

        public void Spark()
        {
            cellGeneration = PopulateBoard();
        }

        public string[] CreateLifeCycle()
        {
            cellGeneration = EvolveCellPopulation(cellGeneration);

            return CreateStringsOfCells(cellGeneration);
        }
    }
}
