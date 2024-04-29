using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Represents a domino tile.
    /// </summary>
    public class OldDomino
    {
        /// <summary>
        /// Gets the value of the first side of the domino.
        /// </summary>
        public int Side1 { get; set; }

        /// <summary>
        /// Gets the value of the second side of the domino.
        /// </summary>
        public int Side2 { get; set; }

        //used to take the name of the component in unity
        public string ComponentName { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Domino"/> class with the specified side values.
        /// </summary>
        /// <param name="side1">The value of the first side of the domino.</param>
        /// <param name="side2">The value of the second side of the domino.</param>
        public OldDomino(int side1, int side2)
        {
            if (side1 < 0 || side1 > 6 || side2 < 0 || side2 > 6)
            {
                throw new InvalidPieceException("The values given as parameters are not valid.");
            }
            Side1 = side1;
            Side2 = side2;
        }

        /// <summary>
        /// Calculates the sum of the values on both sides of the domino.
        /// </summary>
        /// <returns>The sum of the values on both sides.</returns>
        public int SumOfGivenDomino()
        {
            return Side1 + Side2;
        }
        
        /// <summary>
        /// Flip the values of the domino, to be called when the Domino is Still in a hand
        /// </summary>
        /// <returns>The sum of the values on both sides.</returns>
        public void Flip()
        {
            (Side1, Side2) = (Side2, Side1);
        }

        /// <summary>
        /// Returns a string representation of the domino in the format [Side1|Side2].
        /// </summary>
        /// <returns>A string representation of the domino.</returns>
        public override string ToString()
        {
            return $"[{Side1}|{Side2}]";
        }
        }
    
}
