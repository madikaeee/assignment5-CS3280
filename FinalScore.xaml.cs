using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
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
    /// Interaction logic for FinalScore.xaml
    /// </summary>
    public partial class FinalScore : Window
    {
        /// <summary>
        /// accesses main window
        /// </summary>
        private MainWindow mMainWindow;

        /// <summary>
        /// plays sound
        /// </summary>
        private SoundPlayer simpleSound;


        /// <summary>
        /// counstrutor
        /// </summary>
        /// <param name="mw"></param>
        public FinalScore(MainWindow mw)
        {
            try
            {
                InitializeComponent();
                this.mMainWindow=mw;

                showHighScores();
                playEndGameSound();

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// takes you back to the main menu when clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mainMenuNavButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                stopPlayingEndGameSound();
                this.Close();
            }
            catch (Exception ex)
            {
                Debug.Write(ex.StackTrace);
            }
        }


        /// <summary>
        /// displayed high score and added users to the top 10
        /// </summary>
        private void showHighScores()
        {
            try
            {
                Records mRecords = mMainWindow.getGameLogic().getRecords();
                String highScores = "";
                finalNameLabel.Content="Name: \t\t" + this.mMainWindow.getPlayerName();
                finalCorrectLabel.Content="Correct \t\t" +this.mMainWindow.getGameLogic();
                int incorrect = 10-this.mMainWindow.getGameLogic().getPlayer().getScore();
                finalIncorrectLabel.Content="Incorrect: \t"+incorrect;
                finalTimeLabel.Content="Time: \t\t" + this.mMainWindow.getGameLogic().getPlayer().getTime();

                if (mRecords.getRecords().Count()>0)
                {
                    Debug.WriteLine("mRecords.getRecords().Count()= "+ mRecords.getRecords().Count());
                    foreach (HighScore hs in mRecords.getRecords())
                    {
                        highScores += hs.name +"\t\t"+ hs.score+ "/10\t\t"+hs.time+"\n";
                        topTenScoresListBox.Items.Add(hs.name+ "\t\t"+ hs.score +"/10\t\t"+hs.time);
                    }
                    Debug.WriteLine("HighScores:\n"+highScores);
                }
                else
                {
                    Debug.WriteLine("No high score");
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// played end game sound
        /// </summary>
        private void playEndGameSound()
        {
            try
            {
                simpleSound=new SoundPlayer("resources\\sounds\\you-lost-fx_G#_minor.wav");
                simpleSound.Play();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// stops playing sound
        /// </summary>
        private void stopPlayingEndGameSound()
        {
            try
            {
                simpleSound.Stop();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}