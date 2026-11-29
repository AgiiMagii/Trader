using System;

namespace Trader.Business.Game
{
    public class SavedGame
    {
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FilePath { get; set; }
        public GameState State { get; set; }
    }
}
