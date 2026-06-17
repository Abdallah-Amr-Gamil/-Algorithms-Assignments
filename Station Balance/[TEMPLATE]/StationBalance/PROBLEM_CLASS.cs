using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        //Your Code is Here:
        //==================
        /// Fill this function to calculate the minimum imbalance of items
        /// </summary>
        /// <param name="items">array of integers (items' weights)</param>
        /// <param name="N">chambers count (half of the items count) </param>
        /// <returns>the minimum imbalance</returns>
        /// 

        private static void OptimizedSort(int[] arr, int highestvalue)
        {
            if (highestvalue > 10000000)
            {
                Array.Sort(arr);
                return;
            }

            int[] frequencies = new int[highestvalue + 1];
            for (int i = 0; i < arr.Length; i++)
            {
                frequencies[arr[i]]++;
            }
            int currentIndex = 0;
            for (int i = 0; i <= highestvalue; i++)
            {
                for (int count = 0; count< frequencies[i]; count++) {
                    arr[currentIndex++] = i;
                }
            }
        }

        public static int RequiredFunction(int[] items, int N)
        {
            long totalMass = 0;
            int heaviestSpecimen = 0;

            for (int i = 0; i < items.Length; i++)
            {
                int val = items[i];
                totalMass += val;
                if (val > heaviestSpecimen) heaviestSpecimen = val;
            }

            int AM = (int)((totalMass * 2 + N) / (N * 2));
           
            // Sort the items
            OptimizedSort(items, heaviestSpecimen);

            int missingItems = (N * 2) - items.Length;
            int finalImbalance = 0;
            int rightPtr = items.Length - 1;

            if (missingItems == 0)
            {
                for (int i = 0; i < N; i++)
                {
                    int currentDiff = items[i] + items[rightPtr] - AM;
                    if (currentDiff < 0) finalImbalance -= currentDiff;
                    else finalImbalance += currentDiff;
                    rightPtr--;
                }
            }
            else if (missingItems == 1)
            {
                int firstDiff = items[rightPtr] - AM;
                if (firstDiff < 0) finalImbalance -= firstDiff;
                else finalImbalance += firstDiff;
                rightPtr--;

                int loopCount = N - 1;
                for (int i = 0; i < loopCount; i++)
                {
                    firstDiff = items[i] + items[rightPtr] - AM;
                    if (firstDiff < 0) finalImbalance -= firstDiff;
                    else finalImbalance += firstDiff;
                    rightPtr--;
                }
            }

            return finalImbalance;

        }

        #endregion
    }

}
