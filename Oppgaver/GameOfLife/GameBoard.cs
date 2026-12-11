namespace GameOfLife
{
    public class GameBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }


        public GameBoard(int width, int height)
        {
            Width = width < 10 ? 10 : width;
            Height = height < 10 ? 10 : height;
        }

        public int[,] SparkOfLife()
        {
            int[,] initCytos = new int[Width, Height];
            var random = new Random();

            for (int row = 0; row < Width - 1; row++)
            {
                for (int col = 0; col < Height - 1; col++)
                {
                    if (row == 0 || row == Width - 1)
                    {
                        initCytos[row, col] = 0;
                    }
                    else if (col == 0 || col == Height - 1)
                    {
                        initCytos[row, col] = 0;
                    }
                    else
                    {
                        initCytos[row, col] = random.Next(0, 2);
                    }
                }
            }
            return initCytos;
        }
    }
}
