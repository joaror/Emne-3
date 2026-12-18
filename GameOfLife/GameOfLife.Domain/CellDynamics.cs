namespace GameOfLife.Domain
{
    public static class CellDynamics
    {
        public static int[,] EvolveCellPopulation(int[,] oldCellGeneration)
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

        public static int SniffNeighbours(int[,] cellPopulation, int row, int col)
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

        public static int SpawnCellGeneration(int[,] cellPopulation, int row, int col)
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
    }
}
