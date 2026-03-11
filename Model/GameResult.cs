using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Model
{
    /// <summary>
    /// class that stores the final result of a completed game
    /// </summary>
    public class GameResult
    {
        /// <summary>
        /// the player who played the game
        /// </summary>
        public User Player { get; set; }

        /// <summary>
        /// the type of math game that was played
        /// </summary>
        public string GameType { get; set; }

        /// <summary>
        /// total number of correct answers
        /// </summary>
        public int CorrectCount { get; set; }

        /// <summary>
        /// total number of incorrect answers
        /// </summary>
        public int IncorrectCount { get; set; }

        /// <summary>
        /// how long the player took to finish the game in seconds
        /// </summary>
        public int ElapsedSeconds { get; set; }

        /// <summary>
        /// creates a new game result object with default values
        /// </summary>
        public GameResult()
        {
            try
            {
                Player = new User();
                GameType = string.Empty;
                CorrectCount = 0;
                IncorrectCount = 0;
                ElapsedSeconds = 0;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the game result.", ex);
            }
        }
    }
}