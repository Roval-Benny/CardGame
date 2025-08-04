/// <summary>
/// DeckBusiness file
/// </summary>
using CardGame.Model;
using CardGame.Utils;

namespace CardGame.Business
{
    /// <summary>
    /// DeckBusiness class
    /// </summary>
    public class DeckBusiness
    {
        private readonly Deck _deck;

        public DeckBusiness(Deck deck)
        {
            _deck = deck;
        }

        /// <summary>
        /// Shuffle the cards in the deck using Fisher-Yates algorithm
        /// </summary>
        public void Shuffle()
        {
            Utilites.Fisher_Yates<Card>(_deck.Cards);
        }

        /// <summary>
        /// Split the cards according to the number of players
        /// </summary>
        /// <param name="numberOfPlayers">Number of players</param>
        /// <returns>List of cards for each players</returns>
        public List<List<Card>> Deal(int numberOfPlayers)
        {
            var cards = _deck.Cards;
            int cardsPerPlayer = cards.Count / numberOfPlayers;
            List<List<Card>> hands = new();

            for (int i = 0; i < numberOfPlayers; i++)
                hands.Add(cards.Skip(i * cardsPerPlayer).Take(cardsPerPlayer).ToList());

            return hands;
        }
    }
}
