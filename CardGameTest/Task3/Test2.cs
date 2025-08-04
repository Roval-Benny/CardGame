/// <summary>
/// Task 3 - Test 2
/// </summary>
using CardGame.Business;
using CardGame.Model;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace CardGameTest.Task3
{
    /// <summary>
    /// Test2 class
    /// </summary>
    public class Test2
    {
        /// <summary>
        /// Test 2 -  When comparing two cards of the same value, the winner of the next round should win 4 cards
        /// </summary>
        [Fact]
        public void TwoCards_Higher_Should_Win()
        {
            // Arrange & Act
            var playerBusiness = new PlayerBusiness();
            var tieCards = new List<Card>();
            var player1 = new Player("Player 1", new List<Card> { });
            var player2 = new Player("Player 2", new List<Card> { });
            var playedCards = new Dictionary<Player, Card>()
            {
                { player1, new Card(3) },
                { player2, new Card(3) }
            };

            var result1 = playerBusiness.WhoWinsTheRound(playedCards, tieCards);

            playedCards = new Dictionary<Player, Card>()
            {
                { player1, new Card(6) },
                { player2, new Card(3) }
            };

            var result2 = playerBusiness.WhoWinsTheRound(playedCards, tieCards);

            // Assert
            Assert.Contains("No winner in this round", result1);
            Assert.Contains("Player 1 wins this round", result2);
            Assert.True(player1.DiscardPile.Count == 4);
        }
    }
}
