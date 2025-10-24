using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmnet_5_retry
{
    public class Calculator
    {
        /// <summary>
        /// returns result of num1 and num2
        /// </summary>
        /// <param name="number1"></param>
        /// <param name="number2"></param>
        /// <returns></returns>
        public static int Addition(int number1, int number2)
        {
            try
            {
                return number1 + number2;
            }
            catch(Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// returns result of num1 and num2

        /// </summary>
        /// <param name="number1"></param>
        /// <param name="number2"></param>
        /// <returns></returns>
        public static int Subtraction(int number1, int number2)
        {
            try
            {
                return number1-number2;
            }
            catch(Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// returns result of num1 and num2

        /// </summary>
        /// <param name="number1"></param>
        /// <param name="number2"></param>
        /// <returns></returns>
        public static int Multiplication(int number1, int number2)
        {
            try
            {
                return number1*number2;
            }
            catch(Exception e)
            {
                throw e;
            }
        }


        /// <summary>
        /// /// returns result of num1 and num2
        /// </summary>
        /// <param name="number1"></param>
        /// <param name="number2"></param>
        /// <returns></returns>
        public static int Division(int number1, int number2)
        {
            try
            {
                return number1/number2;
            }
            catch(Exception e)
            {
                throw e;
            }
        }

    }
}
