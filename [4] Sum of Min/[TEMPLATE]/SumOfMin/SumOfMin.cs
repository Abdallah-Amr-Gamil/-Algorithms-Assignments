using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    public static class SumOfMin
    {
        #region YOUR CODE IS HERE
        //Your Code is Here:
        //==================
        /// <summary>
        /// Given an UNDIRECTED Graph, calculate the sum of the min value in each connected component
        /// </summary>
        /// <param name="valuesOfVertices">value of each vertex (vertices are named from 0 to |V| - 1)</param>
        /// <param name="edges">array of edges in the graph</param>
        /// <returns>sum of the min value in each component of the graph</returns>
        public static int CalcSumOfMinInComps(int[] valuesOfVertices, KeyValuePair<int, int>[] edges)
        {
            //REMOVE THIS LINE BEFORE START CODING
            //  throw new NotImplementedException();


            if (valuesOfVertices == null || valuesOfVertices.Length == 0)
            {
                return 0;
            }

            int n = valuesOfVertices.Length;
            bool[] visited = new bool[n];
            int totalSum = 0;


            List<int>[] graph = new List<int>[n];
            for (int i = 0; i < n; i++)
            {
                graph[i] = new List<int>();
            }

            if (edges != null)
            {
                for (int i = 0; i < edges.Length; i++)
                {
                    if (edges[i].Key >= 0 && edges[i].Key < n &&
                        edges[i].Value >= 0 && edges[i].Value < n)
                    {
                        graph[edges[i].Key].Add(edges[i].Value);
                        graph[edges[i].Value].Add(edges[i].Key);
                    }
                }
            }
            for (int i = 0; i < n; i++)
            {
                if (!visited[i])
                {
                    int groupMin = valuesOfVertices[i];

                    Queue<int> q = new Queue<int>();
                    q.Enqueue(i);
                    visited[i] = true;

                    while (q.Count > 0)
                    {
                        int curr = q.Dequeue();

                        if (valuesOfVertices[curr] < groupMin)
                        {
                            groupMin = valuesOfVertices[curr];
                        }

                        foreach (int neighbor in graph[curr])
                        {
                            if (!visited[neighbor])
                            {
                                visited[neighbor] = true;
                                q.Enqueue(neighbor);
                            }
                        }
                    }

                    totalSum += groupMin;
                }
            }


            return totalSum;

        }
        #endregion
    }
}