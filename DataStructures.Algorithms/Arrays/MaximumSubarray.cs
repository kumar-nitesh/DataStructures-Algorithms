/********************************************************************************************
 * Maximum Subarray Using Kadane's Algorithm
 * 
 * Source     : LeetCode
 * Difficulty : Medium
 * Problem    : https://leetcode.com/problems/maximum-subarray/
 * Solution   : https://www.youtube.com/watch?v=VMtyGnNcdPw
 * 
 * Time Complexity  : O(n)        
 * Space complexity : O(1) 
 ********************************************************************************************/

namespace DataStructures.Algorithms.Arrays
{
    public class MaximumSubarray : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("53. Maximum Subarray");

            int[] nums = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };
            int result = MaxSubArray(nums);

            Console.WriteLine($"Maximum Subarray Sum: {result}");
        }

        public int MaxSubArray(int[] nums)
        {
            int currentBestSum = nums[0];
            int overallBestSum = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (currentBestSum >= 0)
                {
                    currentBestSum += nums[i];

                }
                else
                {
                    currentBestSum = nums[i];
                }

                if (currentBestSum > overallBestSum)
                {
                    overallBestSum = currentBestSum;
                }
            }

            return overallBestSum;
        }
    }
}
