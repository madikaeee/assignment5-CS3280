using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmnet_5_retry
{
    public class Player
    {
        /// <summary>
        /// Players name
        /// </summary>
        private String name;


        /// <summary>
        /// players age
        /// </summary>
        private int age;

        /// <summary>
        /// players score
        /// </summary>
        private int score;

        /// <summary>
        /// players time
        /// </summary>
        private int time;



        /// <summary>
        /// initaltes player
        /// </summary>
        /// <param name="_name"></param>
        /// <param name="_age"></param>
        public Player(String _name, int _age)
        {
            try
            {
                this.name=_name;
                this.age= _age;
                this.score=0;
                this.time=0;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// increments players score by 1
        /// </summary>
        public void incrementScore()
        {
            try
            {
                score++;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// get player name
        /// </summary>
        /// <returns></returns>
        public String getName()
        {
            try
            {
                return this.name;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// get player score
        /// </summary>
        /// <returns></returns>
        public int getScore()
        {
            try
            {
                return this.score;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// serests players score
        /// </summary>
        public void resetScore()
        {
            try
            {
                this.score=0;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// resets time
        /// </summary>
        public void resetTime()
        {
            try
            {
                this.time=0;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// gets age
        /// </summary>
        /// <returns></returns>
        public int getAge()
        {
            try
            {
                return this.age;
            }
            catch (Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// get competion time
        /// </summary>
        /// <returns></returns>
        public int getTime()
        {
            try
            {
                return this.time;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        ///  set completion time
        /// </summary>
        /// <param name="_time"></param>
        public void setTime(int _time)
        {
            try
            {
                this.time=_time;
            }
            catch (Exception e)
            {
                throw e;
                throw e;
            }
        }
    }
}
