/// <summary>
/// Test2 file
/// </summary>
using CardGame.Model;
using Xunit;

namespace CardGameTest.Task1
{
    /// <summary>
    /// Test2 class
    /// </summary>
    public class Test2
    {
        /// <summary>
        /// Test 2 -  A shuffle function should shuffle a deck
        /// </summary>
        [Fact]
        public void Shuffle_Function_Should_Shuffle_A_Deck()
        {
            // Arrange
            var deck = new Deck();
            Card[] copyCard = new Card[deck.Cards.Count];
            deck.Cards.CopyTo(copyCard, 0);

            // Act
            CardGame.Utils.Utilites.Fisher_Yates(deck.Cards);

            // Assert
            Assert.True(IsShuffled(deck.Cards.ToArray(), copyCard));
        }

        /// <summary>
        /// This method check whether two card lists are shuffled
        /// </summary>
        /// <param name="cards1">Card list 1</param>
        /// <param name="cards2">Card list 2</param>
        /// <returns>bool</returns>
        private bool IsShuffled(Card[] cards1, Card[] cards2)
        {
            int shuffledCount = 0;
            for(int i =0; i < cards1.Length; i++)
            {
                if (cards1[i] != cards2[i]) shuffledCount++;
            }
            return shuffledCount > 0;
        }
    }
}
