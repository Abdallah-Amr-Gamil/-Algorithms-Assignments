using System;
using System.Collections.Generic;
using System.Linq;

namespace Problem
{
    public static class PROBLEM_CLASS
    {
        public class Landmark
        {
            public int Id;
            public int X, Y;
            public bool IsInside;

            public Landmark(int id, int x, int y, bool isInside)
            {
                Id = id;
                X = x;
                Y = y;
                IsInside = isInside;
            }
        }

        #region YOUR CODE IS HERE
        //Your Code is Here:
        //==================
        /// <summary>
        /// Find the shortest path from "goerge" to any of the landmarks that is outside the Honor Stone 
        /// </summary>
        /// <param name="landmarks">list of Landmarks, each with Id, x, y, IsInside </param>
        /// <param name="trails">list of all trails, each consists of landmark1, landmark2, length</param>
        /// <param name="N">number of landmarks</param>
        /// <returns>value of the shortest path from goerge to outside </returns>
        public static int RequiredFunction(List<Landmark> landmarks, List<Tuple<int, int, int>> trails, int N)
        {
            //REMOVE THIS LINE BEFORE START CODING
            // throw new NotImplementedException();


            long[] distFromGorge = new long[N];
            var gorge = landmarks[0];

            
            for (int i = 0; i < N; i++)
            {
                long dx = landmarks[i].X - gorge.X;
                long dy = landmarks[i].Y - gorge.Y;

                distFromGorge[i] = (dx * dx) + (dy * dy);
            }


            List<KeyValuePair<int, int>>[] graph = new List<KeyValuePair<int, int>>[N];
            for (int i = 0; i < N; i++)
            {
                graph[i] = new List<KeyValuePair<int, int>>();
            }

            foreach (var trail in trails)
            {
                int landmarkA = trail.Item1;
                int landmarkB = trail.Item2;
                int weight = trail.Item3;

                if (distFromGorge[landmarkA] < distFromGorge[landmarkB])
                {
                    graph[landmarkA].Add(new KeyValuePair<int, int>(landmarkB, weight));
                }
                else if (distFromGorge[landmarkB] < distFromGorge[landmarkA])
                {
                    graph[landmarkB].Add(new KeyValuePair<int, int>(landmarkA, weight));
                }

            }

            bool[] visited = new bool[N];
            int[] dp = new int[N];
            
            int Solve(int curr)
            {
                //base case
                if (!landmarks[curr].IsInside) return 0;

                if (visited[curr]) return dp[curr];

                int minAns = 10000000;

                for (int i = 0; i < graph[curr].Count; i++)
                {
                    var edge = graph[curr][i];
                    int nextPath = Solve(edge.Key);

                    if (nextPath != 10000000)
                    {
                        if (edge.Value + nextPath < minAns)
                        {
                            minAns = edge.Value + nextPath;
                        }
                    }
                }

                visited[curr] = true;
                dp[curr] = minAns;
                return minAns;
            }
            int result = Solve(0);
            return result;

        }
        #endregion
    }
}