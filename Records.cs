using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmnet_5_retry
{
    public class Records
    {
        /// <summary>
        /// list of all high scores
        /// </summary>
        List<HighScore> records;


        /// <summary>
        /// initates list
        /// </summary>
        public Records()
        {
            try
            {
                this.records=new List<HighScore>();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// add new hughscore to list
        /// </summary>
        /// <param name="entry"></param>
        public void addHighScoreToRecords(HighScore entry) 
        {
            try
            {
                if (this.records.Count<10)
                {
                    records.Add(entry);
                    sortRecordsByScoreAndTime();
                }

                else
                {
                    records.RemoveAt(records.Count-1);
                    records.Add(entry);
                    sortRecordsByScoreAndTime();
                }
            }

            catch(Exception e)
            {
                throw e;
            }
        
        }

        /// <summary>
        /// sorts by best score
        /// </summary>
        public void sortRecordsByScoreAndTime()
        {
            try
            {
                List<HighScore> mSortedList = records.OrderByDescending(o => o.score).ThenBy(x => x.time).ToList();
                records=mSortedList;
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// getter for record list
        /// </summary>
        /// <returns></returns>
        public List<HighScore> getRecords()
        {
            try
            {
                return this.records;
            }
            catch(Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// determines if score is the new highscore
        /// </summary>
        /// <param name="mHighScore"></param>
        /// <returns></returns>
        public Boolean isNewHighScore(HighScore mHighScore)
        {
            try
            {
                if (this.records.Count<10)
                {
                    return true;
                }
                else
                {
                    foreach(HighScore hs in this.records)
                    {
                        if(mHighScore.CompareTo(hs) < 0)
                        {
                            return true;
                        }
                    }
                    return false;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
