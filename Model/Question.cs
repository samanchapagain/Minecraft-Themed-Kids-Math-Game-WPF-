using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Model
{
    /// <summary>
    /// class that represents a single math question in the game
    /// </summary>
    public class Question
    {
        /// <summary>
        /// first number used in the math problem
        /// </summary>
        public int Number1 { get; set; }

        /// <summary>
        /// second number used in the math problem
        /// </summary>
        public int Number2 { get; set; }

        /// <summary>
        /// operator symbol such as + - × or ÷
        /// </summary>
        public string OperatorSymbol { get; set; }

        /// <summary>
        /// correct answer for the math question
        /// </summary>
        public int CorrectAnswer { get; set; }

        /// <summary>
        /// text that will be displayed to the player
        /// </summary>
        public string DisplayText
        {
            get
            {
                try
                {
                    return $"{Number1} {OperatorSymbol} {Number2} = ?";
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while creating the question display text.", ex);
                }
            }
        }
    }
}