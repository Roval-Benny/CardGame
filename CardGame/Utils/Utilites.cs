/// <summary>
/// Utilites file
/// </summary>
namespace CardGame.Utils
{
    /// <summary>
    /// Utilites class
    /// </summary>
    public class Utilites
    {
        /// <summary>
        /// Fisher_Yates shuffle alogithm
        /// </summary>
        /// <typeparam name="T">type of Data</typeparam>
        /// <param name="cards">list of data</param>
        public static void Fisher_Yates<T>(List<T> cards)
        {
            Random random = new Random();
            int n = cards.Count;
            while (n > 1){
                int k = random.Next(n);
                n--;
                (cards[k], cards[n]) = (cards[n], cards[k]);
            }
        }
    }
}
