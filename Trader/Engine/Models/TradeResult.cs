using System.Collections.Generic;
using Trader.Business.Products;
using Trader.UI.Messages;

namespace Trader.Engine.Models
{
    public class TradeResult
    {
        public bool Success { get; set; }
        public bool IsGameOver { get; set; }
        public Product Offer { get; set; }
        public List<GameMessage> Messages { get; } = new List<GameMessage>();
    }

    public class QuantityEvaluation
    {
        public int Quantity { get; set; }
        public string Info { get; set; }
        public GameMessage Message { get; set; }
    }
}
