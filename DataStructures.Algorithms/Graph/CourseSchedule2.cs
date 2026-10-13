/********************************************************************************************
 * Course Schedule II (Kahn's Algorithm Using BFS)
 * 
 * Source     : LeetCode
 * Difficulty : Graph - Medium
 * Problem    : https://leetcode.com/problems/course-schedule-ii
 * Solution   : https://www.youtube.com/watch?v=tggiFvaxjrY
 * Time Complexity  : O(v + e)        
 * Space Complexity : O(v) 
 ********************************************************************************************/

namespace DataStructures.Algorithms.Graph
{
    public class CourseSchedule2 : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("210. Course Schedule II");

            int numCourses = 4;

            int[][] prerequisites =
            {
                new int[] { 1, 0 },
                new int[] { 2, 0 },
                new int[] { 3, 1 },
                new int[] { 3, 2 }
            };

            int[] order = FindOrder(numCourses, prerequisites);

            Console.WriteLine("Course order: " + string.Join(", ", order));
        }

        public int[] FindOrder(int numCourses, int[][] prerequisites)
        {
            int[] inDegree = new int[numCourses];
            List<int>[] graph = new List<int>[numCourses];
            List<int> order = new List<int>();

            for(int i = 0; i < numCourses; i++)
            {
                graph[i] = new List<int>();
            }

            foreach(var prerequisite in prerequisites)
            {
                int course = prerequisite[0];
                int prereq = prerequisite[1];
                graph[prereq].Add(course);
                inDegree[course]++;
            }

            Queue<int> queue = new Queue<int>();
            for (int i = 0; i < numCourses; i++)
            {
                if (inDegree[i] == 0)
                    queue.Enqueue(i);
            }


            while (queue.Count > 0)
            {
                int course = queue.Dequeue();
                order.Add(course);

                foreach (int neighbor in graph[course])
                {
                    inDegree[neighbor]--;
                    if (inDegree[neighbor] == 0)
                    {
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if(order.Count != numCourses)
            {
                return new int[0]; // Cycle detected, return empty array
            }

            return order.ToArray();
        }
    }
}
