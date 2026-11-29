namespace Trader.Lib
{
    public class GameMessage
    {
        public GameMessage(string text, MessageType type)
        {
            Text = text;
            Type = type;
        }

        public string Text { get; }
        public MessageType Type { get; }
    }
}
