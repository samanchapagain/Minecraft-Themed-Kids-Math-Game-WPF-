using MathGame.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MathGame
{
    /// <summary>
    /// interaction logic for FinalScoreWindow.xaml
    /// </summary>
    public partial class FinalScoreWindow : Window
    {
        /// <summary>
        /// stores the completed game result
        /// </summary>
        private GameResult result;

        /// <summary>
        /// reference to the main menu window
        /// </summary>
        private MainWindow mainMenu;

        /// <summary>
        /// creates the final score window and loads the score information
        /// </summary>
        /// <param name="result">the completed game result</param>
        /// <param name="mainWindow">reference to the main menu window</param>
        public FinalScoreWindow(GameResult result, MainWindow mainWindow)
        {
            try
            {
                InitializeComponent();
                this.result = result;
                this.mainMenu = mainWindow;
                LoadScoreData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// loads the game result values into the score labels
        /// </summary>
        private void LoadScoreData()
        {
            try
            {
                lblName.Text = $"Name: {result.Player.Name}";
                lblAge.Text = $"Age: {result.Player.Age}";
                lblGameType.Text = $"Game Type: {result.GameType}";
                lblCorrect.Text = $"Correct Answers: {result.CorrectCount}";
                lblIncorrect.Text = $"Incorrect Answers: {result.IncorrectCount}";
                lblTime.Text = $"Time Took: {result.ElapsedSeconds} seconds";
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading score data.", ex);
            }
        }

        /// <summary>
        /// shows the main menu again when the score window is closed
        /// </summary>
        private void Window_Closing(object sender, CancelEventArgs e)
        {
            try
            {
                mainMenu.Show();
                mainMenu.ResumeMenuMusic();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// returns the player back to the main menu when the return button is clicked
        /// </summary>
        private void btnReturn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                mainMenu.Show();
                mainMenu.ResumeMenuMusic();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}