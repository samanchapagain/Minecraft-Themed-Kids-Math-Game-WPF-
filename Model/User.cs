using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Model
{
    /// <summary>
    /// class that stores basic player information for the game
    /// </summary>
    public class User
    {
        /// <summary>
        /// name of the player
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// age of the player
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// creates a new user object with default values
        /// </summary>
        public User()
        {
            try
            {
                Name = string.Empty;
                Age = 0;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the user.", ex);
            }
        }
    }
}