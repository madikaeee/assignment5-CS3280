using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace assignmnet_5_retry
{
    /// <summary>
    /// logic for PlayerInfo
    /// </summary>
    public partial class PlayerInfo : Window
    {
        MainWindow mMainWindow;
        public PlayerInfo(MainWindow mw)
        {
            try
            {
                InitializeComponent();
                this.mMainWindow = mw;
                playerNameTextBox.Text=mMainWindow.getPlayerName();
                int age = mMainWindow.getPlayerAge();
                if (age<0)
                {
                    playerAgeTextBox.Text="";
                }
                else
                {
                    playerAgeTextBox.Text=""+age;
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// saves players info
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void savePlayerInfoButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool resName = validateNameInput();
                bool resAge = validateAgeInput();
                if(resName && resAge)
                {
                    String name = playerNameTextBox.Text;
                    int age = -1;
                    bool res = int.TryParse(playerAgeTextBox.Text, out age);
                    if (res)
                    {
                        mMainWindow.getGameLogic().createNewPlayer(name, age);
                        mMainWindow.closePlayerWindow();
                    }
                }
            }
            catch(Exception ex)
            {
                Debug.Write(ex.StackTrace);
            }
        }


        /// <summary>
        /// checks if a name was input
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void playerNameTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Return || e.Key == Key.Enter)
                {
                    bool res = validateNameInput();
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.StackTrace);
            }
        }

        /// <summary>
        /// checks if age was input
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void playerAgeTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if(e.Key==Key.Return ||e.Key == Key.Enter)
                {
                    bool res = validateAgeInput();
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.StackTrace);
            }

        }
        
        /// <summary>
        /// makes sure name is valid
        /// </summary>
        /// <returns></returns>
        private bool validateNameInput()
        {
            try
            {
                if (playerNameTextBox.Text.Equals(""))
                {
                    playerNameErrorLabel.Content= "Please enter a name";
                    return false;
                }
                else if (IsAllLetters(playerNameTextBox.Text))
                {
                    playerNameErrorLabel.Content="";
                    return true;
                }
                playerNameErrorLabel.Content="Please only use letters";
                return false;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// validates age
        /// </summary>
        /// <returns></returns>
        private bool validateAgeInput()
        {
            try
            {
                if (playerAgeTextBox.Text.Equals(""))
                {
                    playerAgeErrorLabel.Content="Please enter an age";
                    return false;
                }
                else if (IsAllDigits(playerAgeTextBox.Text))
                {
                    playerAgeErrorLabel.Content="";
                    return true;
                }
                playerAgeErrorLabel.Content="Please only enter a number";
                return false;

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// checks if only letters were used
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public bool IsAllLetters(string s)
        {
            try
            {
                foreach (char c in s)
                {
                    if (!Char.IsLetter(c))
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// checks if all numbers were used
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public bool IsAllDigits(string s)
        {
            try
            {
                foreach (char c in s)
                {
                    if (!char.IsDigit(c))
                    {
                        return false;
                    }
                }
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// checks if text changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void playerNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            validateNameInput();
        }

        /// <summary>
        /// checks if text changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void playerAgeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            validateAgeInput();
        }
    }
}

