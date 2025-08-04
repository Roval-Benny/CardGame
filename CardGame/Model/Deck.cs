/// <summary>
/// This is a model class for Deck
/// </summary>
namespace CardGame.Model
{
    /// <summary>
    /// Deck class
    /// </summary>
    public class Deck
    {
        public List<Card> Cards { get; set; } = new List<Card>();

        public Deck()
        {
            // since the card count is always 40
            for (int i = 1; i <= 10; i++)
                for (int j = 0; j < 4; j++)
                    Cards.Add(new Card(i));
        }

        public int Count { get { return Cards.Count;} }
    }
}
