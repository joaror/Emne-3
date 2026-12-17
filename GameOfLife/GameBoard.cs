using System.Text;

namespace GameOfLife
{
    public class GameBoard
    {
        private readonly int _width;
        private readonly int _height;
        private int[,] _cellGeneration;
        public bool IsAlive { get; private set; } = false;

        public GameBoard(int height, int width)
        {
            _width = width < 10 ? 10 : width;
            _height = height < 10 ? 10 : height;
            _cellGeneration = new int[_height, _width];
        }

        private int[,] PopulateBoard()
        {
            int[,] generationZero = new int[_height, _width];
            var random = new Random();

            for (int row = 0; row < _height - 1; row++)
            {
                for (int col = 0; col < _width - 1; col++)
                {
                    if (row == 0 || row == _height - 1)
                    {
                        generationZero[row, col] = 0;
                    }
                    else if (col == 0 || col == _width - 1)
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

        private static int[,] EvolveCellPopulation(int[,] oldCellGeneration)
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

        private static int SpawnCellGeneration(int[,] cellPopulation, int row, int col)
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

        private static int SniffNeighbours(int[,] cellPopulation, int row, int col)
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

        public void Spark()
        {
            IsAlive = true;
            _cellGeneration = PopulateBoard();
        }

        public string[] CreateLifeCycle()
        {
            _cellGeneration = EvolveCellPopulation(_cellGeneration);
            return CreateStringsOfCells(_cellGeneration);
        }
    }
}
