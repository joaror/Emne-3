namespace GameOfLife.Domain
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

        public void Spark()
        {
            IsAlive = true;
            _cellGeneration = CreateOrganism.PopulateBoard(_height, _width);
        }

        public int[,] CreateLifeCycle()
        {
            _cellGeneration = CellDynamics.EvolveCellPopulation(_cellGeneration);
            return _cellGeneration;
        }
    }
}
