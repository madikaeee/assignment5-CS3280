using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace assignmnet_5_retry
{
    public class HighScore
    {
        /// <summary>
        /// player score
        /// </summary>
        public int score;

        /// <summary>
        /// player name
        /// </summary>
        public String name;

        //player time
        public int time;

        /// <summary>
        /// creates new highschore with users info
        /// </summary>
        /// <param name="_name"></param>
        /// <param name="_score"></param>
        /// <param name="_time"></param>
        public HighScore(String _name, int _score, int _time)
        {
            try
            {
                this.score=_score;
                this.name=_name;
                this.time=_time;
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// compares scores
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(HighScore other)
        {
            try
            {
                if (this.score>other.score)
                {
                    return 1;
                }

                else if (this.score==other.score)
                {
                    if (this.time<other.time)
                    {
                        return 1;
                    }
                    else if (this.time==other.time)
                    {
                        return 0;
                    }
                    else
                    {
                        return -1;
                    }
                }
                else
                {
                    return -1;
                }
              
            }
            catch(Exception e)
            {
                throw e;
            }
        }

    }
}
