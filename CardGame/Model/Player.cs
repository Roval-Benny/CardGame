/// <summary>
/// This is a model class for Player
/// </summary>
namespace CardGame.Model
{
    /// <summary>
    /// Player class
    /// </summary>
    public class Player
    {
        public Queue<Card> DrawPile { get; set; }
        public List<Card> DiscardPile { get; set; } = new List<Card>();
        public string Name { get; private set; }

        public Player(string name, List<Card> startingCards)
        {
            Name = name;
            DrawPile = new Queue<Card>(startingCards);
        }

        public int TotalCards => DrawPile.Count + DiscardPile.Count;
        public bool HasLost => TotalCards == 0;
    }
}
