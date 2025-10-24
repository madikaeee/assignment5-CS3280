using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace assignmnet_5_retry
{
    public class GameLogic
    {
        /// <summary>
        /// player object
        /// </summary>
        private Player mPlayer;

        /// <summary>
        /// records of Highscore
        /// </summary>
        private Records mRecords;

        /// <summary>
        /// random number genreator
        /// </summary>
        private Random mRandom;


        /// <summary>
        /// first num in equation
        /// </summary>
        private int number1;

        /// <summary>
        /// second num in equation
        /// </summary>
        private int number2;

        /// <summary>
        /// coorect anser to qustion
        /// </summary>
        private int correctAnswer;

        /// <summary>
        /// what time of game was selected
        /// </summary>
        private String gameType;


        /// <summary>
        /// constructor
        /// </summary>
        public GameLogic()
        {
            try
            {
                this.mRandom=new Random();
                this.mRecords=new Records();
                this.number1=0;
                this.number2=0;
                this.correctAnswer=0;
                this.gameType="";
            }

            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// gets questions for each gametype
        /// </summary>
        /// <returns></returns>
        public String getQuestion()
        {
            try
            {
                switch (gameType)
                {
                    case "+":
                        return createAdditionQuestion();

                    case "-":
                        return createSubtractionQuestion();
                    case "*":
                        return createMultiplicationQuestion();
                    case "/":
                        return createDivisionQuestion();
                    default:
                        return "";
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// displayed correct answer
        /// </summary>
        /// <returns></returns>
        public String getQuestionWithAnswer()
        {
            try
            {
                return number1+" "+gameType+" "+number2+ " = " +correctAnswer;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// checks if answer is correct
        /// </summary>
        /// <param name="answer"></param>
        /// <param name="num1"></param>
        /// <param name="num2"></param>
        /// <returns></returns>
        public Boolean checkAnswer(int answer, int num1, int num2)
        {
            try
            {
                correctAnswer=0;
                switch (gameType)
                {
                    case "+":
                        correctAnswer=Calculator.Addition(num1, num2);
                        if (answer== correctAnswer)
                        {
                            mPlayer.incrementScore();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    case "-":
                        correctAnswer=Calculator.Subtraction(num1, num2);
                        if (answer==correctAnswer)
                        {
                            mPlayer.incrementScore();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    case "*":
                        correctAnswer=Calculator.Multiplication(num1, num2);
                        if (answer==correctAnswer)
                        {
                            mPlayer.incrementScore();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    case "/":
                        correctAnswer=Calculator.Division(num1, num2);
                        if (answer==correctAnswer)
                        {
                            mPlayer.incrementScore();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    default:
                        return false;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// created addition question for game
        /// </summary>
        /// <returns></returns>
        public String createAdditionQuestion()
        {
            try
            {
                number1=getRandomNumber();
                number2=getRandomNumber();
                return number1+" + "+number2+" =?";
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// sub questionf or game
        /// </summary>
        /// <returns></returns>
        public String createSubtractionQuestion()
        {
            try
            {
                number1=getRandomNumber();
                number2=getRandomNumber();
                return number1 + " - "+number2+" =?";
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// mult question for game
        /// </summary>
        /// <returns></returns>
        public String createMultiplicationQuestion()
        {
            try
            {
                number1=getRandomNumber();
                number2=getRandomNumber();
                return number1 + " * "+ number2+" =?";
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// div question for game
        /// </summary>
        /// <returns></returns>
        public String createDivisionQuestion()
        {
            try
            {
                number2=getRandomDenominator();
                number1=getRandomNumerator(number2);
                return number1+"/"+number2+" =?";
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// creates new player
        /// </summary>
        /// <param name="name"></param>
        /// <param name="age"></param>
        public void createNewPlayer(String name, int age)
        {
            try
            {
                this.mPlayer=new Player (name, age);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// creates highschore with all player info
        /// </summary>
        /// <returns></returns>
        public HighScore createHighScore()
        {
            try
            {
                return new HighScore(this.mPlayer.getName(), this.mPlayer.getScore(), this.mPlayer.getTime());
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// add to records
        /// </summary>
        /// <param name="highScore"></param>
        public void addHighScoreToRecords(HighScore highScore)
        {
            try
            {
                if (this.mRecords.isNewHighScore(highScore))
                {
                    this.mRecords.addHighScoreToRecords(highScore);
                }

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// num between 1 and 10 
        /// </summary>
        /// <returns></returns>
        public int getRandomDenominator()
        {
            try
            {
                return mRandom.Next(1, 11);
            }

            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// get num between 1 and 10
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public int getRandomNumerator(int num)
        {
            try
            {
                return num* mRandom.Next(1, 11);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// getter for random num
        /// </summary>
        /// <returns></returns>
        public int getRandomNumber()
        {
            try
            {
                return mRandom.Next(10)+1;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// getter for player
        /// </summary>
        /// <returns></returns>
        public Player getPlayer()
        {
            try
            {
                return this.mPlayer;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// getter or records
        /// </summary>
        /// <returns></returns>
        public Records getRecords()
        {
            try
            {
                return this.mRecords;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

      /// <summary>
      /// getter for num1
      /// </summary>
      /// <returns></returns>

        public int getNumber1()
        {
            try
            {
                return this.number1;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// getter for num2
        /// </summary>
        /// <returns></returns>
        public int getNumber2()
        {
            try
            {
                return this.number2;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// setter for gameType
        /// </summary>
        /// <param name="type"></param>
        public void setGameType(String type)
        {
            try
            {
                this.gameType=type;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

}
