/// <summary>
/// Test1 file
/// </summary>
using CardGame.Model;
using Xunit;

namespace CardGameTest.Task1
{
    /// <summary>
    /// Test1 class
    /// </summary>
    public class Test1
    {
        /// <summary>
        /// Test 1 - A new deck should contain 40 cards
        /// </summary>
        [Fact]
        public void Deck_Should_Contains_Fourty_Cards()
        {
            // Arrange & Act
            var deck = new Deck();

            // Assert
            Assert.True(deck.Count == 40);
        }
    }
}
