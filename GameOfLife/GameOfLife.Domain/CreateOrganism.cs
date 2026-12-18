namespace GameOfLife.Domain
{
    public static class CreateOrganism
    {
        public static int[,] PopulateBoard(int _height, int _width)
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
    }
}
