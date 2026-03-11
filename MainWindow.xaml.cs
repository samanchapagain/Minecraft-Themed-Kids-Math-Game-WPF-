using MathGame.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MathGame
{
    /// <summary>
    /// interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// background music player for the main menu
        /// </summary>
        private MediaPlayer introMusic = new MediaPlayer();

        /// <summary>
        /// keeps track of whether the menu music is muted
        /// </summary>
        private bool isMuted = false;

        /// <summary>
        /// creates a new main window
        /// </summary>
        public MainWindow()
        {
            try
            {
                InitializeComponent();
                StartIntroMusic();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// starts the background music for the main menu
        /// </summary>
        private void StartIntroMusic()
        {
            try
            {
                introMusic.Open(new Uri("Sounds/intro.wav", UriKind.Relative));
                introMusic.Volume = 0.5;

                introMusic.MediaEnded += (s, e) =>
                {
                    try
                    {
                        introMusic.Position = TimeSpan.Zero;
                        introMusic.Play();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                };

                introMusic.Play();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while starting the intro music.", ex);
            }
        }

        /// <summary>
        /// resumes the menu music when the user comes back to the main menu
        /// </summary>
        public void ResumeMenuMusic()
        {
            try
            {
                if (isMuted)
                {
                    introMusic.Volume = 0;
                }
                else
                {
                    introMusic.Volume = 0.5;
                }

                introMusic.Position = TimeSpan.Zero;
                introMusic.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// starts the game after checking the user's input
        /// </summary>
        /// <param name="sender">the button that raised the event</param>
        /// <param name="e">event data for the click</param>
        private void btnStartGame_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lblError.Visibility = Visibility.Collapsed;
                lblError.Content = "";

                string validationMessage = ValidateInput();

                if (!string.IsNullOrWhiteSpace(validationMessage))
                {
                    lblError.Content = validationMessage;
                    lblError.Visibility = Visibility.Visible;
                    return;
                }

                User player = new User
                {
                    Name = txtName.Text.Trim(),
                    Age = int.Parse(txtAge.Text.Trim())
                };

                string gameType = GetSelectedGameType();

                introMusic.Stop();

                GameWindow gameWindow = new GameWindow(player, gameType, this);
                this.Hide();
                gameWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// validates the name, age, and selected game type
        /// </summary>
        /// <returns>an error message if something is wrong, otherwise an empty string</returns>
        private string ValidateInput()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    return "Please enter your name to continue.";
                }

                if (!int.TryParse(txtAge.Text.Trim(), out int age) || age < 3 || age > 10)
                {
                    return "Please enter a valid age between 3 and 10.";
                }

                if (string.IsNullOrWhiteSpace(GetSelectedGameType()))
                {
                    return "Please select a game type to continue.";
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while validating the input.", ex);
            }
        }

        /// <summary>
        /// gets the selected game type from the radio buttons
        /// </summary>
        /// <returns>the selected game type, or an empty string if none is selected</returns>
        private string GetSelectedGameType()
        {
            try
            {
                if (rdoAdd.IsChecked == true)
                {
                    return "Add";
                }

                if (rdoSubtract.IsChecked == true)
                {
                    return "Subtract";
                }

                if (rdoMultiply.IsChecked == true)
                {
                    return "Multiply";
                }

                if (rdoDivide.IsChecked == true)
                {
                    return "Divide";
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while getting the selected game type.", ex);
            }
        }

        /// <summary>
        /// mutes or unmutes the main menu music
        /// </summary>
        /// <param name="sender">the button that raised the event</param>
        /// <param name="e">event data for the click</param>
        private void btnMute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!isMuted)
                {
                    introMusic.Volume = 0;
                    btnMute.Content = "Unmute Music";
                    isMuted = true;
                }
                else
                {
                    introMusic.Volume = 0.5;
                    btnMute.Content = "Mute Music";
                    isMuted = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}