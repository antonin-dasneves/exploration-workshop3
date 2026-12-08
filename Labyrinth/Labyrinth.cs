using Labyrinth.Build;
using Labyrinth.Crawl;
using Labyrinth.Events;
using Labyrinth.Tiles;
using System.Text;

namespace Labyrinth
{
    public partial class Labyrinth
    {
        /// <summary>
        /// Labyrinth with walls, doors and collectable items.
        /// </summary>
        /// <param name="builder">Builder used to create the labyrinth.</param>
        /// <exception cref="ArgumentException">Thrown when string argument reveals inconsistent map sizes or characters with no starting position.</exception>
        /// <exception cref="NotSupportedException">Thrown for multiple doors (resp. key locations) before key locations (resp. doors).</exception>
        public Labyrinth(IBuilder builder)
        {
            (_tiles, _startPosition) = Build(builder);
            if (_tiles.GetLength(0) < 3 || _tiles.GetLength(1) < 3)
            {
                throw new ArgumentException("Labyrinth must be at least 3x3");
            }
            if (_startPosition == IBuilder.InvalidPosition)
            {
                throw new ArgumentException("Labyrinth must have at least one starting position marked with x");
            }
            Width = _tiles.GetLength(0);
            Height = _tiles.GetLength(1);
        }

        private static (Tile[,] Tiles, (int, int) StartPosition) Build(IBuilder builder)
        {
            var startPosition = IBuilder.InvalidPosition;
            EventHandler<StartEventArgs> StartPositionHandler =
                (_, args) => startPosition = (args.X, args.Y);
            builder.StartPositionParsed += StartPositionHandler;
            try
            {
                return (builder.Build(), startPosition);
            }
            finally
            {
                builder.StartPositionParsed -= StartPositionHandler;
            }
        }

        /// <summary>
        /// Labyrinth width (number of columns).
        /// </summary>
        public int Width { get; private init; }

        /// <summary>
        /// Labyrinth height (number of rows).
        /// </summary>
        public int Height { get; private init; }

        /// <summary>
        /// An ascii representation of the labyrinth.
        /// </summary>
        /// <returns>Formatted string</returns>
        public override string ToString() => ToString(_tiles);

        public static string ToString(Tile[,] tiles)
        {
            var res = new StringBuilder();

            for (int y = 0; y < tiles.GetLength(1); y++)
            {
                for (int x = 0; x < tiles.GetLength(0); x++)
                {
                    res.Append(tiles[x, y] switch
                    {
                        Room => ' ',
                        Wall => '#',
                        Door => '/',
                        _ => throw new NotSupportedException("Unknown tile type")
                    });
                }
                res.AppendLine();
            }
            return res.ToString();
        }

        public ICrawler NewCrawler()
        {
            return new Crawler(_startPosition, Direction.North, this);
        }

        public Tile getTile(int x, int y)
        {
            return _tiles[x, y];
        }

        private readonly Tile[,] _tiles;
        private (int, int) _startPosition;
    }
}