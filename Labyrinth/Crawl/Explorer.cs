using Labyrinth.Tiles;

namespace Labyrinth.Crawl
{
    public class Explorer(ICrawler crawler, Random? random = null)
    {
        private readonly Random _random = random ?? Random.Shared;

        public void GetOut(int n)
        {
            bool canContinue;
            for (var i = 0; i < n; i++)
            {
                if (crawler.FacingTile == Outside.Singleton)
                {
                    return;
                }

                var turns = _random.Next(3);
                for (var turn = 0; turn < turns; turn++)
                {
                    crawler.TurnLeft();
                }

                canContinue = false;
                for (var direction = 0; direction < 4; direction++)
                {
                    if (crawler.FacingTile == Outside.Singleton)
                    {
                        return;
                    }

                    if (crawler.FacingTile.IsTraversable)
                    {
                        canContinue = true;
                        break;
                    }

                    crawler.TurnLeft();
                }

                if (!canContinue)
                {
                    return;
                }

                crawler.Walk();
            }
            if (crawler.FacingTile == Outside.Singleton)
            {
                return;
            }
        }
    }
}