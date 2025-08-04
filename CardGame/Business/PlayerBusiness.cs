/// <summary>
/// PlayerBusiness file
/// </summary>
using CardGame.Model;

namespace CardGame.Business
{
    /// <summary>
    /// PlayerBusiness class
    /// </summary>
    public class PlayerBusiness
    {
        /// <summary>
        /// Draw a card for player
        /// </summary>
        /// <param name="player">Player</param>
        /// <returns>Card</returns>
        public Card? DrawCard(Player player)
        {
            if (player == null)
                return null;
            if (player.DrawPile.Count == 0)
                ReOrder(player);
            return player.DrawPile.Count > 0 ? player.DrawPile.Dequeue() : null;
        }

        /// <summary>
        /// If player has no card left in DrawPile, then shuffle the cards in DiscardPile and move those to DrawPile
        /// </summary>
        /// <param name="player">Player</param>
        public void ReOrder(Player player)
        {
            if (player.DiscardPile.Count == 0) return;
            var rng = new Random();
            player.DiscardPile = player.DiscardPile.OrderBy(_ => rng.Next()).ToList();
            player.DrawPile = new Queue<Card>(player.DiscardPile);
            player.DiscardPile.Clear();
        }

        /// <summary>
        /// Add card to DiscardPile
        /// </summary>
        /// <param name="player">Player</param>
        /// <param name="cards">list of cards</param>
        public void AddToDiscardPile(Player player, params Card[] cards)
        {
            player.DiscardPile.AddRange(cards);
        }

        /// <summary>
        /// Check which player has greater card value
        /// </summary>
        /// <param name="playedCards">Dictionary of player and card</param>
        /// <param name="tieCards">tie cards</param>
        /// <returns>string</returns>
        public string WhoWinsTheRound(Dictionary<Player, Card> playedCards, List<Card> tieCards)
        {
            tieCards.AddRange(playedCards.Values);

            int highest = playedCards.Max(p => p.Value.Value);
            var roundWinners = playedCards.Where(p => p.Value.Value == highest).ToList();
            string result;

            // if a player have highest value card then declare that player as winner of round and give all other player cards to the winner
            // else keep all the cards in tieCards
            if (roundWinners.Count == 1)
            {
                var winner = roundWinners[0].Key;
                AddToDiscardPile(winner, tieCards.ToArray());
                result = $"{winner.Name} wins this round\n";
                tieCards.Clear();
            }
            else
            {
                result = "No winner in this round\n";
            }
            return result;
        }
    }
}
