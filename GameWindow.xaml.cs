using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Media;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace assignmnet_5_retry
{
    /// <summary>
    /// Interaction logic for GameWindow.xaml
    /// </summary>
    public partial class GameWindow : Window
    {

        /// <summary>
        /// accessor between Windows and GameLogic
        /// </summary>
        private MainWindow mMainWindow;
        /// <summary>
        ///keep track of the current round
        /// </summary>
        private int round;

        /// <summary>
        ///keep track of count down
        /// </summary>
        private int time;

        /// <summary>
        /// player has submitted a valid answer
        /// </summary>
        private Boolean answered;

        /// <summary>
        /// hold answer submitted by the player
        /// </summary>
        private int answer;
        /// <summary>
        /// record how fast the game is completed
        /// </summary>
        private int playerTimeCount;

        /// <summary>
        /// wait between question
        /// </summary>
        private Boolean wait;

        /// <summary>
        /// Timer used for count down
        /// </summary>
        private System.Timers.Timer secondTimer;

        /// <summary>
        /// Timer used for waiting after each quesrtion
        /// </summary>
        private System.Timers.Timer waitTimer;


        public GameWindow(MainWindow mw)
        {


            InitializeComponent();
            this.mMainWindow=mw;
            InitalizeGame();


        }

        /// <summary>
        /// sets up the game
        /// </summary>
        private void InitalizeGame()
        {
            round=0;
            time=20;
            playerTimeCount=0;
            answered=false;
            wait=true;
            answer=0;
            mMainWindow.getGameLogic().getPlayer().resetScore();
            mMainWindow.getGameLogic().getPlayer().resetTime();
            gameScoreLabel.Content="0";
            gameTimerLabel.Content="20";
            playGame();
        }



        /// <summary>
        /// checks if user has entered an answer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gameCheckAnswerButton_Click(object sender, RoutedEventArgs e)
        {

            if (int.TryParse(gameAnswerTextBox.Text, out answer))
            {
                answered = true;
                gameInputErrorLabel.Content = "";
            }
            else
            {
                gameInputErrorLabel.Content = "Please insert a number";
            }
        }


        /// <summary>
        /// checks if answer is entered
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void gameAnswerTextBox_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.Key == Key.Return || e.Key == Key.Enter)
            {
                if (int.TryParse(gameAnswerTextBox.Text, out answer))
                {
                    answered = true;
                    gameInputErrorLabel.Content = "";
                }
                else
                {
                    gameInputErrorLabel.Content = "Please input a number";
                }
            }

        }

        /// <summary>
        /// sets up game
        /// </summary>
        private void playGame()
        {

            startRound();

        }


        /// <summary>
        /// ends game, gets corrent, incorrect and time of game
        /// </summary>
        private void endGame()
        {
            try
            {
                Debug.WriteLine("Correct: \t" + this.mMainWindow.getGameLogic().getPlayer().getScore());
                Debug.WriteLine("Incorrect: \t" + (10 - this.mMainWindow.getGameLogic().getPlayer().getScore()));
                Debug.WriteLine("Time: \t" + (10 - this.mMainWindow.getGameLogic().getPlayer().getTime()));
                mMainWindow.getGameLogic().getPlayer().setTime(playerTimeCount);
                mMainWindow.addHighScoreToRecord();

                this.Close();

                mMainWindow.showFinalScoreWindow(); // cant figure out why the results window will not open
            }

            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
            }



        }


        /// <summary>
        /// starts game timer
        /// </summary>
        private void startRound()
        {

            round++;
            time=20;
            answered=false;
            gameTimerLabel.Content=""+time.ToString();
            gameQuestionLabel.Content=getQuestion();
            gameAnswerValidationLabel.Content="";
            gameInputErrorLabel.Content="";
            startTimer();


        }

        /// <summary>
        /// after each answer is submitted, you get a message and then a new question comes
        /// </summary>
        private void endRound()
        {


            int num1 = mMainWindow.getGameLogic().getNumber1();
            int num2 = mMainWindow.getGameLogic().getNumber2();
            Boolean correct = mMainWindow.getGameLogic().checkAnswer(answer, num1, num2);
            gameScoreLabel.Content=""+mMainWindow.getGameLogic().getPlayer().getScore();
            gameQuestionLabel.Content=""+mMainWindow.getGameLogic().getPlayer().getScore();
            playerTimeCount+=(20-time);
            if (correct)
            {
                gameAnswerValidationLabel.Content="Good job!";
                playCorrectSound();
            }
            else
            {
                gameAnswerValidationLabel.Content="You almost got it!";
                playWrongSound();
            }
            gameAnswerTextBox.Text="";
            startWaitTimer();


        }


        /// <summary>
        /// gets the timer to start
        /// </summary>
        private void startTimer()
        {
            try
            {
                secondTimer = new System.Timers.Timer();
                secondTimer.Elapsed += new ElapsedEventHandler(OnTimedEvent);
                secondTimer.Interval = 1000;
                secondTimer.Enabled = true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
            }

        }

        /// <summary>
        /// decrements time
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        private void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            try
            {
                time--;
                gameTimerLabel.Dispatcher.Invoke(new Action(UpdateTimerText));
            }
            catch (Exception e2)
            {
                Debug.WriteLine(e2.StackTrace);
            }
        }


        /// <summary>
        /// updates timer label
        /// </summary>
        private void UpdateTimerText()
        {


            gameTimerLabel.Content=time.ToString();
            if (time<=0 || answered)
            {
                secondTimer.Stop();
                endRound();
            }


        }


        /// <summary>
        /// starts timer then waits after question, updates before moving to next question
        /// </summary>
        private void startWaitTimer()
        {
            try
            {
                waitTimer = new System.Timers.Timer();
                waitTimer.Elapsed += new ElapsedEventHandler(OnWaitTimedEvent);
                waitTimer.Interval = 2000;
                waitTimer.Enabled = true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
            }
        }

        /// <summary>
        /// starts new round or ends game
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        private void OnWaitTimedEvent(object source, ElapsedEventArgs e)
        {

            wait=false;
            waitTimer.Enabled=false;
            waitTimer.Close();

            if (round<10)
            {
                Dispatcher.Invoke(startRound);
            }
            else
            {
                Dispatcher.Invoke(endGame);
            }
        }


        /// <summary>
        /// gets question for user
        /// </summary>
        /// <returns></returns>
        private String getQuestion()
        {

            return mMainWindow.getGameLogic().getQuestion();

        }


        /// <summary>
        /// plays the correct sound 
        /// </summary>
        private void playCorrectSound()
        {
            try
            {
                SoundPlayer simpleSound = new SoundPlayer("winning-game-sound-effect.wav");
                simpleSound.Play();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
            }
        }

        /// <summary>
        /// plays wrong sound if answer is wrong
        /// </summary>
        private void playWrongSound()
        {
            try
            {
                SoundPlayer simpleSound = new SoundPlayer("lost-a-life-fx_F_minor.wav");
                simpleSound.Play();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.StackTrace);
            }
        }



        private void gameAnswerTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {

                if (int.TryParse(gameAnswerTextBox.Text, out int number))
                {
                    gameInputErrorLabel.Content="";
                }
                else
                {
                    gameInputErrorLabel.Content="";
                }
            }


            catch (Exception ex)
            {
                Debug.WriteLine(ex.StackTrace);
            }
        }
    }
    }
    
    

