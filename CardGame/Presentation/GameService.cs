/// <summary>
/// GameService class contains logics for game play
/// </summary>
using CardGame.Business;
using CardGame.Model;

namespace CardGame.Presentation
{
    /// <summary>
    /// GameService class
    /// </summary>
    public class GameService
    {
        private readonly DeckBusiness _deckBusiness;
        private readonly PlayerBusiness _playerBusiness;
        private List<Card> _tieCards;
        private List<Player> _players;

        public GameService(int numberOfPlayers)
        {
            var deck = new Deck();
            _deckBusiness = new DeckBusiness(deck);
            _playerBusiness = new PlayerBusiness();
            _tieCards = new List<Card>();
            _players = new List<Player>();
            Initialize(numberOfPlayers);
        }

        /// <summary>
        /// Executes the main game loop, repeatedly playing rounds until only one player remains.
        /// </summary>
        public void Play()
        {
            while (_players.Count(p => !p.HasLost) > 1)
            {
                PlayRound();
                
                // filter out all lost players, means only valid players reassign to _players
                _players = _players.Where(p => !p.HasLost).ToList();
            }

            var winner = _players.FirstOrDefault(p => !p.HasLost);
            Console.WriteLine(winner != null
                ? $"{winner.Name} wins the game!"
                : "No winner - all players eliminated.");
        }

        /// <summary>
        /// Initialize the neccessary components and split the cards according to the number of players
        /// </summary>
        /// <param name="numberOfPlayers">Number of players</param>
        private void Initialize(int numberOfPlayers)
        {
            _deckBusiness.Shuffle();
            var cardList = _deckBusiness.Deal(numberOfPlayers);
            for (int i = 0; i < numberOfPlayers; i++)
            {
                _players.Add(new Player($"Player {i + 1}", cardList[i]));
            }
        }

        /// <summary>
        /// Plays a single round of the game where each active player draw a card and the highest card wins
        /// </summary>
        private void PlayRound()
        {
            Dictionary<Player, Card> playedCards = new();

            // draw cards for each players
            foreach (var player in _players)
            {
                var card = _playerBusiness.DrawCard(player);
                if (card != null)
                    playedCards[player] = card;
            }

            foreach (var entry in playedCards)
                Console.WriteLine($"{entry.Key.Name} ({entry.Key.TotalCards + 1} cards): {entry.Value}");

            if (playedCards.Count < 2) return;

            var output = _playerBusiness.WhoWinsTheRound(playedCards, _tieCards);
            Console.WriteLine(output);
        }

        
    }
}
