using MathGame.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Media;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace MathGame
{
    /// <summary>
    /// interaction logic for GameWindow.xaml
    /// </summary>
    public partial class GameWindow : Window
    {
        /// <summary>
        /// stores the current player
        /// </summary>
        private User player;

        /// <summary>
        /// stores the current game
        /// </summary>
        private Game game;

        /// <summary>
        /// stores a reference to the main menu
        /// </summary>
        private MainWindow mainMenu;

        /// <summary>
        /// timer used to count elapsed seconds
        /// </summary>
        private DispatcherTimer timer;

        /// <summary>
        /// stores the elapsed seconds
        /// </summary>
        private int elapsedSeconds;

        /// <summary>
        /// tracks whether the user is returning to the main menu
        /// </summary>
        private bool returningToMenu;

        /// <summary>
        /// creates the game window
        /// </summary>
        public GameWindow(User player, string gameType, MainWindow mainWindow)
        {
            try
            {
                InitializeComponent();

                this.player = player;
                this.game = new Game(gameType);
                this.mainMenu = mainWindow;
                elapsedSeconds = 0;
                returningToMenu = false;

                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;

                lblPlayerInfo.Text = $"player: {player.Name} | age: {player.Age} | type: {game.GameType}";
                lblTimer.Text = "time: 0 seconds";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// updates the timer every second
        /// </summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                elapsedSeconds++;
                lblTimer.Text = $"time: {elapsedSeconds} seconds";
            }
            catch (Exception ex)
            {
                timer.Stop();
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// starts the game
        /// </summary>
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                game.StartGame();
                timer.Start();

                btnStart.IsEnabled = false;
                btnSubmit.IsEnabled = true;
                txtAnswer.IsEnabled = true;
                txtAnswer.Focus();

                DisplayCurrentQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// submits the current answer
        /// </summary>
        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SubmitCurrentAnswer();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// cancels the game and returns to the main menu
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ReturnToMainMenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// lets the user press enter to submit an answer
        /// </summary>
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter && btnSubmit.IsEnabled && txtAnswer.IsEnabled)
                {
                    SubmitCurrentAnswer();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// shows the current question
        /// </summary>
        private void DisplayCurrentQuestion()
        {
            try
            {
                Question question = game.GetCurrentQuestion();
                lblQuestionNumber.Text = $"question {game.CurrentQuestionNumber} of 10";
                lblQuestion.Text = question.DisplayText;
                txtAnswer.Clear();
                txtAnswer.Focus();
            }
            catch (Exception ex)
            {
                throw new Exception("error displaying the current question.", ex);
            }
        }

        /// <summary>
        /// checks the user's answer and moves to the next question
        /// </summary>
        private void SubmitCurrentAnswer()
        {
            try
            {
                if (!game.IsStarted)
                {
                    MessageBox.Show("please click start before answering.", "game not started", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (!int.TryParse(txtAnswer.Text.Trim(), out int userAnswer))
                {
                    lblFeedback.Content = "please enter a valid whole number.";
                    lblFeedback.Foreground = Brushes.Red;
                    lblFeedback.Visibility = Visibility.Visible;
                    txtAnswer.Clear();
                    txtAnswer.Focus();
                    return;
                }

                bool isCorrect = game.SubmitAnswer(userAnswer);

                if (isCorrect)
                {
                    lblFeedback.Content = "correct!";
                    lblFeedback.Foreground = Brushes.Green;
                    PlaySound("Sounds/yes.wav");
                }
                else
                {
                    lblFeedback.Content = "incorrect!";
                    lblFeedback.Foreground = Brushes.Red;
                    PlaySound("Sounds/no.wav");
                }

                lblFeedback.Visibility = Visibility.Visible;
                txtAnswer.Clear();

                if (game.IsComplete)
                {
                    EndGame();
                }
                else
                {
                    DisplayCurrentQuestion();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("error submitting the answer.", ex);
            }
        }

        /// <summary>
        /// plays a wav sound file
        /// </summary>
        private void PlaySound(string filePath)
        {
            try
            {
                SoundPlayer sound = new SoundPlayer(filePath);
                sound.Play();
            }
            catch (Exception ex)
            {
                throw new Exception("error playing the sound file.", ex);
            }
        }

        /// <summary>
        /// ends the game and opens the final score window
        /// </summary>
        private void EndGame()
        {
            try
            {
                timer.Stop();

                GameResult result = new GameResult
                {
                    Player = player,
                    GameType = game.GameType,
                    CorrectCount = game.CorrectCount,
                    IncorrectCount = game.IncorrectCount,
                    ElapsedSeconds = elapsedSeconds
                };

                FinalScoreWindow finalScoreWindow = new FinalScoreWindow(result, mainMenu);
                Hide();
                finalScoreWindow.Show();
            }
            catch (Exception ex)
            {
                throw new Exception("error ending the game.", ex);
            }
        }

        /// <summary>
        /// returns the user to the main menu
        /// </summary>
        private void ReturnToMainMenu()
        {
            try
            {
                returningToMenu = true;
                timer.Stop();
                mainMenu.Show();
                mainMenu.ResumeMenuMusic();
                Close();
            }
            catch (Exception ex)
            {
                throw new Exception("error returning to the main menu.", ex);
            }
        }

        /// <summary>
        /// handles the window closing event
        /// </summary>
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                if (!returningToMenu)
                {
                    timer.Stop();
                    mainMenu.Show();
                    mainMenu.ResumeMenuMusic();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}