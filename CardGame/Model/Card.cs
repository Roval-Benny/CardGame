/// <summary>
/// This is a model class for Card
/// </summary>
namespace CardGame.Model
{
    /// <summary>
    /// Card class
    /// </summary>
    public class Card
    {
        public int Value { get; set; }

        /// <summary>
        /// Constructor initalize the value
        /// </summary>
        /// <param name="value">value of the card</param>
        public Card(int value)
        {
            Value = value;
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
