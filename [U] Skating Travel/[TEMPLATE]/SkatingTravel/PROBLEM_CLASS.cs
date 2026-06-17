using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem
{
    public static class PROBLEM_CLASS
    {
        #region YOUR CODE IS HERE
        //Your Code is Here:
        //==================
        /// <summary>
        /// Ali Baba decides to go on a skating travel in the alpine mountain. He has stolen a pair of skis and a trail map listing 
        /// the mountain’s surfaces and slopes (n in total), and he wants to ski from surface S to surface T where a treasure is exists. 
        /// </summary>
        /// <param name="vertices">array of surfaces and their elevations </param>
        /// <param name="edges">array of trails and their lengths </param>
        /// <param name="startVertex">name of the start surface to begin from it</param>
        /// <returns>the minimum valid distance from source “S” to target “T”.</returns>
        public static int RequiredFunction(Dictionary<string, int> vertices, Dictionary<KeyValuePair<string, string>, int> edges, string startVertex)
        {
            //REMOVE THIS LINE BEFORE START CODING
            // throw new NotImplementedException();

            // create an adjacency list to represent the graph, where each surface points to a list of tuples containing the neighboring surface and the slope length
            var adjacencyData = vertices.ToDictionary(v => v.Key, v => new List<Tuple<string, int>>());

            var edgeList = edges.ToList();
            for (int i = 0; i < edgeList.Count; i++)
            {
                var connection = edgeList[i];
                string p1 = connection.Key.Key;
                string p2 = connection.Key.Value;
                int weight = connection.Value;

                if (vertices[p1] > vertices[p2])
                    adjacencyData[p1].Add(new Tuple<string, int>(p2, weight));
                else if (vertices[p2] > vertices[p1])
                    adjacencyData[p2].Add(new Tuple<string, int>(p1, weight));
            }

            // list of surfaces sorted by elevation (descending ) 
            //Topological Sort
            List<string> prioritizedSurfaces = new List<string>(vertices.Keys);
            prioritizedSurfaces.Sort((node1, node2) => vertices[node2].CompareTo(vertices[node1]));


            var minTravelDist = new Dictionary<string, int>();
            // initializel distance to all surfaces as infinity
            foreach (var surface in vertices.Keys)
            {
                minTravelDist[surface] = int.MaxValue;
            }

            //  the distance of the starting surface is 0
            if (minTravelDist.ContainsKey(startVertex))
            {
                minTravelDist[startVertex] = 0;
            }


            for (int i = 0; i < prioritizedSurfaces.Count; i++)
            {
                string currentPoint = prioritizedSurfaces[i];
                int distSoFar = minTravelDist[currentPoint];

                if (distSoFar == int.MaxValue)
                    continue;

                var reachableEdges = adjacencyData[currentPoint];
                foreach (var edge in reachableEdges)
                {
                    string destination = edge.Item1;
                    int slopeLength = edge.Item2;

                    int potentialDist = distSoFar + slopeLength;

                    if (potentialDist < minTravelDist[destination])
                    {
                        minTravelDist[destination] = potentialDist;
                    }
                }
            }


            return minTravelDist["T"];
            // time complexity : O(V log V + E)


        }
        #endregion
    }
}
