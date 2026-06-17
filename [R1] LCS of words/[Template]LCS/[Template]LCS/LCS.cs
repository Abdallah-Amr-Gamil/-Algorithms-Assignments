using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _Template_LCS
{
    // *****************************************
    // DON'T CHANGE CLASS OR FUNCTION NAME
    // YOU CAN ADD FUNCTIONS IF YOU NEED TO
    // *****************************************

    class LCS
    {

        //Your Code is Here:
        //==================
        /// <summary>
        /// given two sentences, find the max number of common subsequence words.
        /// </summary>
        /// <param name="s1">1st sentence</param>
        /// <param name="s2">2nd sentence</param>
        /// <param name="s1length">number of words in 1st sentence</param>
        /// <param name="s2length">number of words in 2nd sentence</param>
        /// <returns>max number of common subsequence words between s1 & s2</returns>
        public static int MaximumCommonWords(string[] s1, string[] s2, int s1length, int s2length)
        {
            //throw new NotImplementedException();

            //  Step 1: define extra storage and initialize it by zero for dynamic programming
            int rows = s1length + 1;
            int cols = s2length + 1;
            int[,] CommonWords_Arr = new int[rows, cols];

            // bottom up [loop]

            for (int r = 1; r < rows; r++)
            {
                for (int c = 1; c < cols; c++)
                {
                    if (s1[r - 1] != s2[c - 1])
                    {
                        if (CommonWords_Arr[r - 1, c] >= CommonWords_Arr[r, c - 1])
                            CommonWords_Arr[r, c] = CommonWords_Arr[r - 1, c];
                        else
                            CommonWords_Arr[r, c] = CommonWords_Arr[r, c - 1];
                    }
                    else
                    {
                        CommonWords_Arr[r, c] = CommonWords_Arr[r - 1, c - 1] + 1;
                    }
                }
            }

            return CommonWords_Arr[s1length, s2length];
            // time complexity: O(s1length * s2length)

        }


    }
}
