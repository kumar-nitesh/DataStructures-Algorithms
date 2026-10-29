/********************************************************************************************
 * Maximize the Minimum Powered City
 * 
 * Source     : LeetCode
 * Difficulty : Hard
 * Problem    : https://leetcode.com/problems/maximize-the-minimum-powered-city/
 * 
 * Time Complexity  : O(n log M) ~ M is possible range of power values  
 * Space complexity : O(n) 
 ********************************************************************************************/

using System.Reflection.Metadata;

namespace DataStructures.Algorithms.BinarySearch
{
    internal class MaxMinPower : IExecute
    {
        public void Execute()
        {
            Console.WriteLine("#################LeetCode#####################");
            Console.WriteLine("2528.Maximize the Minimum Powered City");

            int[] stations = { 1, 2, 4, 5, 0 };
            int r = 1, k = 2;
            Console.WriteLine(MaxPower(stations, r, k));
        }

        public long MaxPower(int[] stations, int r, int k)
        {
            int n = stations.Length;
            long[] stationCoverageDiff = new long[n + 1];

            // Difference Array Technique
            // It stores the difference between the current element and the previous element 
            // Reduces a range update to an O(1) constant time
            for (int i = 0; i < n; i++)
            {
                int left = Math.Max(0, i - r);
                int right = Math.Min(n, i + r + 1);
                stationCoverageDiff[left] += stations[i];
                stationCoverageDiff[right] -= stations[i];
            }


            // Binary Search to find answer
            long low = stations.Min();
            long high = stations.Sum(x => (long)x) + k;
            long result = 0;

            while (low <= high)
            {
                long mid = low + (high - low) / 2;
                if (FeasibilityCheck(stationCoverageDiff, mid, r, k))
                {
                    result = mid;
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }
            return result;
        }

        private bool FeasibilityCheck(long[] stationCoverageDiff, long val, int r, int k)
        {
            int n = stationCoverageDiff.Length - 1;
            long[] diff = (long[])stationCoverageDiff.Clone();
            long sum = 0;
            long remaining = k;

            for (int i = 0; i < n; i++)
            {
                sum += diff[i];

                if (sum < val)
                {
                    long add = val - sum;
                    if (remaining < add)
                    {
                        return false;
                    }

                    remaining -= add;
                    int end = Math.Min(n, i + 2 * r + 1);
                    diff[end] -= add;
                    sum += add;
                }
            }
            return true;
        }

    }
}
