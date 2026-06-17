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
        //Your Code is Here:
        //==================
        /// <summary>
        /// Use the matrix-based method to calculate the bounded finonacci 
        /// </summary>
        /// <param name="N">Index of the required fibonacci</param>
        /// <returns>bounded fibonacci value at N</returns>
        /// 

        private static long[,] BASIC_MATRIX = { { 1, 1 }, { 1, 0 } };
        private const long MODULE = 1000000;

        static long[,] MatrixMultiplication(long[,] x, long[,] y)
        {
            long[,] z = new long[2, 2];
            

            //Matrix multiplication law
            z[0, 0] = (x[0, 0] * y[0, 0] + x[0, 1] * y[1, 0]) % MODULE;
            z[1, 0] = (x[1, 0] * y[0, 0] + x[1, 1] * y[1, 0]) % MODULE;
            z[0, 1] = (x[0, 0] * y[0, 1] + x[0, 1] * y[1, 1]) % MODULE;
            z[1, 1] = (x[1, 0] * y[0, 1] + x[1, 1] * y[1, 1]) % MODULE;

            return z;
        }


        static long[,] MatPow(long[,] Mtrx , long power)
        {
            //Base case
            if (power == 1)
                return Mtrx;
            
            //Divide 
            long[,] half_pow_matrix = MatPow(Mtrx, power / 2);

            //Combine
            long[,] res = MatrixMultiplication(half_pow_matrix, half_pow_matrix);
           
            if((power & 1)!=0)
                res = MatrixMultiplication(res, Mtrx);

            return res;

        }
        

        static public long RequiredFunction(long N)
        {
            if (N == 0)
                return 0;
            if (N == 1)
                return 1;

            long[,] final_Matrix = MatPow(BASIC_MATRIX, N);
            

            return final_Matrix[0,1];
           //OR   return final_Matrix[1,0];

            //  my code represent by:  T(N) = T(N/2) + O(1)  =====> [ O(log N) ]
        }
        #endregion
    }
}
