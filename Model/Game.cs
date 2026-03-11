using MathGame.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Model
{
    /// <summary>
    /// Handles all game logic including generating questions
    /// and checking answers.
    /// </summary>
    public class Game
    {
        /// <summary>
        /// Total number of questions in the game.
        /// </summary>
        private const int TotalQuestions = 10;

        /// <summary>
        /// Random number generator.
        /// </summary>
        private Random random;

        /// <summary>
        /// List of generated questions.
        /// </summary>
        private List<Question> questions;

        /// <summary>
        /// Index of the current question.
        /// </summary>
        private int currentQuestionIndex;

        /// <summary>
        /// Type of game (Add, Subtract, Multiply, Divide).
        /// </summary>
        public string GameType { get; private set; }

        /// <summary>
        /// Number of correct answers.
        /// </summary>
        public int CorrectCount { get; private set; }

        /// <summary>
        /// Number of incorrect answers.
        /// </summary>
        public int IncorrectCount { get; private set; }

        /// <summary>
        /// Indicates if the game has started.
        /// </summary>
        public bool IsStarted { get; private set; }

        /// <summary>
        /// Returns true if all questions are finished.
        /// </summary>
        public bool IsComplete
        {
            get
            {
                try
                {
                    return currentQuestionIndex >= TotalQuestions;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error checking if game is complete.", ex);
                }
            }
        }

        /// <summary>
        /// Current question number for display.
        /// </summary>
        public int CurrentQuestionNumber
        {
            get
            {
                try
                {
                    return currentQuestionIndex + 1;
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving question number.", ex);
                }
            }
        }

        /// <summary>
        /// Creates a new Game instance.
        /// </summary>
        /// <param name="gameType">Selected math type</param>
        public Game(string gameType)
        {
            try
            {
                random = new Random();
                questions = new List<Question>();
                currentQuestionIndex = 0;
                CorrectCount = 0;
                IncorrectCount = 0;
                IsStarted = false;
                GameType = gameType;

                GenerateQuestions();
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating game.", ex);
            }
        }

        /// <summary>
        /// Starts the game.
        /// </summary>
        public void StartGame()
        {
            try
            {
                IsStarted = true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error starting game.", ex);
            }
        }

        /// <summary>
        /// Returns the current question.
        /// </summary>
        public Question GetCurrentQuestion()
        {
            try
            {
                if (!IsStarted)
                    throw new Exception("Game has not started.");

                if (IsComplete)
                    throw new Exception("No more questions.");

                return questions[currentQuestionIndex];
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving question.", ex);
            }
        }

        /// <summary>
        /// Submits the player's answer.
        /// </summary>
        /// <param name="userAnswer">Answer entered by player</param>
        /// <returns>true if correct</returns>
        public bool SubmitAnswer(int userAnswer)
        {
            try
            {
                Question current = questions[currentQuestionIndex];

                bool correct = userAnswer == current.CorrectAnswer;

                if (correct)
                    CorrectCount++;
                else
                    IncorrectCount++;

                currentQuestionIndex++;

                return correct;
            }
            catch (Exception ex)
            {
                throw new Exception("Error submitting answer.", ex);
            }
        }

        /// <summary>
        /// Generates all game questions.
        /// </summary>
        private void GenerateQuestions()
        {
            try
            {
                questions.Clear();

                for (int i = 0; i < TotalQuestions; i++)
                {
                    questions.Add(GenerateQuestion());
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating questions.", ex);
            }
        }

        /// <summary>
        /// Generates a single question based on game type.
        /// </summary>
        private Question GenerateQuestion()
        {
            try
            {
                switch (GameType)
                {
                    case "Add":
                        return GenerateAddition();

                    case "Subtract":
                        return GenerateSubtraction();

                    case "Multiply":
                        return GenerateMultiplication();

                    case "Divide":
                        return GenerateDivision();

                    default:
                        throw new Exception("Invalid game type.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating question.", ex);
            }
        }

        /// <summary>
        /// Creates an addition question.
        /// </summary>
        private Question GenerateAddition()
        {
            try
            {
                int n1 = random.Next(1, 11);
                int n2 = random.Next(1, 11);

                return new Question
                {
                    Number1 = n1,
                    Number2 = n2,
                    OperatorSymbol = "+",
                    CorrectAnswer = n1 + n2
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating addition question.", ex);
            }
        }

        /// <summary>
        /// Creates a subtraction question without negative answers.
        /// </summary>
        private Question GenerateSubtraction()
        {
            try
            {
                int n1 = random.Next(1, 11);
                int n2 = random.Next(1, 11);

                if (n2 > n1)
                {
                    int temp = n1;
                    n1 = n2;
                    n2 = temp;
                }

                return new Question
                {
                    Number1 = n1,
                    Number2 = n2,
                    OperatorSymbol = "-",
                    CorrectAnswer = n1 - n2
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating subtraction question.", ex);
            }
        }

        /// <summary>
        /// Creates a multiplication question.
        /// </summary>
        private Question GenerateMultiplication()
        {
            try
            {
                int n1 = random.Next(1, 11);
                int n2 = random.Next(1, 11);

                return new Question
                {
                    Number1 = n1,
                    Number2 = n2,
                    OperatorSymbol = "×",
                    CorrectAnswer = n1 * n2
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating multiplication question.", ex);
            }
        }

        /// <summary>
        /// Creates a division question with whole number answers.
        /// </summary>
        private Question GenerateDivision()
        {
            try
            {
                int divisor = random.Next(1, 11);
                int answer = random.Next(1, 11);

                int dividend = divisor * answer;

                return new Question
                {
                    Number1 = dividend,
                    Number2 = divisor,
                    OperatorSymbol = "÷",
                    CorrectAnswer = answer
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error generating division question.", ex);
            }
        }
    }
}