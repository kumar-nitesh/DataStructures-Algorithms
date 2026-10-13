/********************************************************************************************
 * Sliding Window Maximum
 * 
 * Source     : LeetCode
 * Difficulty : Hard
 * Problem    : https://leetcode.com/problems/sliding-window-maximum
 * Solution   : https://www.youtube.com/watch?v=MCvGwtkqJS0
 * 
 * Time Complexity  : O(n)        
 * Space complexity : O(1) 
 ********************************************************************************************/

namespace DataStructures.Algorithms.Patterns.SlidingWindow
{
    internal class SlidingWindowMaximum : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("###LeetCode###");
            Console.WriteLine("239. Sliding Window Maximum");

            int[] nums = new int[] { 1, 3, -1, -3, 5, 3, 6, 7 };
            var result = MaxSlidingWindow(nums, 3);
            Console.WriteLine("[" + string.Join(", ", result) + "]");
        }

        public int[] MaxSlidingWindow(int[] nums, int k)
        {
            int n = nums.Length;

            int[] result = new int[n - k + 1];

            var deque = new LinkedList<int>();

            for (int i = 0; i < n; i++)
            {
                //Remove expired indices.
                while (deque.Count > 0 && deque.First.Value <= i - k)
                {
                    deque.RemoveFirst();
                }

                // Remove smaller or equal values.
                while (deque.Count > 0 && deque.Last.Value <= nums[i])
                {
                    deque.RemoveLast();
                }

                // Add current index.
                deque.AddLast(i);

                // Record the maximum for each complete window.
                if (i >= k - 1)
                {
                    result[i - k + 1] = nums[deque.First.Value];
                }
            }

            return result;
        }
    }
}
