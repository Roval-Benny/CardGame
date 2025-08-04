/// <summary>
/// Test1 file
/// </summary>
using CardGame.Business;
using CardGame.Model;
using System.Linq;
using Xunit;

namespace CardGameTest.Task2
{
    /// <summary>
    /// Test1 class
    /// </summary>
    public class Test1
    {
        /// <summary>
        /// Test -  If a player with an empty draw pile tries to draw a card, 
        /// the discard pile is shuffled into the draw pile.
        /// </summary>
        [Fact]
        public void DiscardPile_Is_Shuffled_Into_DrawPile()
        {
            // Arrange
            var deck = new Deck();
            var deckBusiness = new DeckBusiness(deck);
            var playerBusiness = new PlayerBusiness();

            // Act
            deckBusiness.Shuffle();
            var cardList = deckBusiness.Deal(1)[0];
            var player = new Player("Player 1", cardList.Take(20).ToList());
            while (player.DrawPile.Count > 0)
            {
                var drawPile = playerBusiness.DrawCard(player);
                if (drawPile != null)
                    player.DiscardPile.Add(drawPile);
            }
            var drawPileCount = player.DrawPile.Count;
            var shuffledCardFromDiscardPile = playerBusiness.DrawCard(player);

            // Assert
            Assert.Equal(0, drawPileCount); // check drawPile is empty
            Assert.NotNull(shuffledCardFromDiscardPile);
        }
    }
}
