using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    // *****************************************
    // DON'T CHANGE CLASS OR FUNCTION NAME
    // YOU CAN ADD FUNCTIONS IF YOU NEED TO
    // *****************************************
    public static class PROBLEM_CLASS
    {
        #region YOUR CODE IS HERE 

        public enum SOLUTION_TYPE { NAIVE, EFFICIENT };
        public static SOLUTION_TYPE solType = SOLUTION_TYPE.EFFICIENT;

        //Your Code is Here:
        //==================
        /// Write an efficient algorithm to get the maximum profit by selling the computer shop
        /// </summary>
        /// <param name="car1_load">The load car 1 can carry</param>
        /// <param name="car2_load">The load car 2 can carry</param>
        /// <param name="N">The number of items in the shop</param>
        /// <param name="loads">The weights of items exist</param>
        /// <param name="prices">The prices of items exist</param>
        /// <returns>The maximum profit</returns>
        static public int RequiredFunction(int car1_load, int car2_load, int N, int[] loads, int[] prices)
        {
            //REMOVE THIS LINE BEFORE START CODING
            //throw new NotImplementedException();

            //Initialization
            int maxLoad_car1 = car1_load + 1;
            int maxLoad_car2 = car2_load + 1;
            int totalItems = N;
            int[,] bestProfit_Arr = new int[maxLoad_car1, maxLoad_car2];

            for (int i = 0; i < totalItems; i++)
            {
                int currentWeight = loads[i];
                int currentPrice = prices[i];

                for (int w1 = car1_load; w1 >= 0; w1--)                             //  0  0  0  0  0
                {                                                                   //  0  0  0  0  0
                    for (int w2 = car2_load; w2 >= 0; w2--)                         //  0  0  0  0  0              
                    {                                                               //  0  0  0  0  0        
                        int Ignore_option = bestProfit_Arr[w1, w2];


                        int option1 = 0;
                        if (w1 >= currentWeight)
                            option1 = currentPrice + bestProfit_Arr[w1 - currentWeight, w2];

                        int option2 = 0;
                        if (w2 >= currentWeight)
                            option2 = currentPrice + bestProfit_Arr[w1, w2 - currentWeight];

                        int best_option = Ignore_option;

                        if (option1 > best_option) 
                            best_option = option1;
                        if (option2 > best_option) 
                            best_option = option2;

                        bestProfit_Arr[w1, w2] = best_option;
                    }
                }
            }

            return bestProfit_Arr[car1_load, car2_load];

            // time complexity: O(N * car1_load * car2_load)
        }
        #endregion
    }
}
