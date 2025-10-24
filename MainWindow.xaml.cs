using System.Diagnostics;
using System.Linq.Expressions;
using System.Media;
using System.Security.Cryptography.X509Certificates;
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

namespace assignmnet_5_retry
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// GameLogic object instance field
        /// </summary>
        private GameLogic mGameLogic;

        private Player player;

        /// <summary>
        /// PlayerInfoWindow object instance field
        /// </summary>
        private PlayerInfo mPlayerInfoWindow;

        /// <summary>
        /// FinalScoreWindow object instance field
        /// </summary>
        private FinalScore mFinalScoreWindow;

        /// <summary>
        /// GameWindow object instance field
        /// </summary>
        private GameWindow mGameWindow;     

        /// <summary>
        /// Sound player to play space sound at start
        /// </summary>
        SoundPlayer simpleSound;



        public MainWindow()
        {
        
                InitializeComponent();
                InitalizeGameLogicClasses();
                InitializeGameWindows();
                hideMainErrorLabel();
                //playStartGameSound();
         
        }

        public void InitalizeGameLogicClasses()
        {
          
                mGameLogic=new GameLogic();
           
        }

        public void InitializeGameWindows()
        {
            
                mPlayerInfoWindow= new PlayerInfo(this);
         
           
        }

        private void userInfoNavButton_Click(object sender, RoutedEventArgs e)
        {
           
                hideMainErrorLabel();
                showPlayerWindow();
         
        }

        private void highScoresNavButton_Click(object sender, RoutedEventArgs e)
        {
          
                hideMainErrorLabel();
                showFinalScoreWindow();
     
        }

        private void playGameNavButton_Click(object sender, RoutedEventArgs e)
        {
           
                if (mGameLogic.getPlayer() !=null)
                {
                    hideMainErrorLabel();
                }
                else
                {
                    showMainErrorLabel();
                }
        }

        public void addHighScoreToRecord()
        {
            
                mGameLogic.addHighScoreToRecords(this.mGameLogic.createHighScore());
            }
          

        public void showGameWindow()
        {
            
                //stopPlayingStartGameSound();
                mGameWindow=new GameWindow(this);
                mGameWindow.ShowDialog();
           
          
        }

        public void closeGameWindow()
        {
            
                mGameWindow.Close();
        }

        public void showPlayerWindow()
        {
           
                mPlayerInfoWindow=new PlayerInfo(this);
                mPlayerInfoWindow.ShowDialog();
           
        }

        public void closePlayerWindow()
        {
            
                mPlayerInfoWindow.Close();
           
        }

        public void showFinalScoreWindow()
        {
            mFinalScoreWindow=new FinalScore(this);
            mFinalScoreWindow.ShowDialog();
        }

        public void closeFinalScoreWindow()
        {
            
            
                mFinalScoreWindow.Close();
            }
           
        
       
       
        public void showMainErrorLabel()
        {
          
                mainErrorLabel.Content="Please Enter Player Info First!";
            
            
        }

        public void hideMainErrorLabel()
        {
         
                mainErrorLabel.Content="";
            }

        public Player getPlayer()
        {
            return player;
        }

        public GameLogic getGameLogic()
        {

               return mGameLogic;

         
        }

       

        public String getPlayerName()
        {

            return mGameLogic?.getPlayer()?.getName() ?? "";
        }

        public int getPlayerAge()
        {


            return mGameLogic?.getPlayer()?.getAge() ?? -1;


        }

        //private void playStartGameSound()
        //{
        //    try
        //    {
        //        simpleSound=new SoundPlayer("../../resources/sounds/space-radio_65bpm_B_major.wav");
        //        simpleSound.Play();
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //}

        //private void stopPlayingStartGameSound()
        //{
        //    try
        //    {
        //        simpleSound.Stop();
        //    }
        //    catch (Exception e)
        //    {
        //        throw e;
        //    }
        //}

        private void additionGameSelectButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                getGameLogic().setGameType("+");
                showGameWindow();
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
            }
        }

        private void subtractionGameSelectButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                getGameLogic().setGameType("-");
                showGameWindow();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
            }
        }

        private void multiplicationGameSelectButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {
                getGameLogic().setGameType("*");
                showGameWindow();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
            }
        }

        private void divisionGameSelectButton_Checked(object sender, RoutedEventArgs e)
        {
            try
            {

                getGameLogic().setGameType("/");
                showGameWindow();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
            }
        }

            
        
    }
}

            
       
        