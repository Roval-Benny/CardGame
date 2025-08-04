
using CardGame.Business;
using CardGame.Model;
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;
/// <summary>
/// Task 3 Test1 file
/// </summary>
namespace CardGameTest.Task3
{
    /// <summary>
    /// Test 1 class
    /// </summary>
    public class Test1
    {
        /// <summary>
        /// Test 1 -  When comparing two cards, the higher card should win
        /// </summary>
        [Fact]
        public void TwoCards_Higher_Should_Win()
        {
            // Arrange
            var playerBusiness = new PlayerBusiness();
            var playedCards = new Dictionary<Player, Card>()
            {
                { new Player("Player 1", new List<Card>{ }), new Card(3) },
                { new Player("Player 2", new List<Card>{ }), new Card(4) }
            };


            // Act
            var result = playerBusiness.WhoWinsTheRound(playedCards, new List<Card>());

            // Assert
            Assert.Contains("Player 2 wins this round", result);
        }
    }
}
