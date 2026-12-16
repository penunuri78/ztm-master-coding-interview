namespace CodingExercises.Arrays;

public partial class Arrays
{
    /*
    Given an integer array nums, find the subarray with the largest sum, and return its sum. 

    Example 1:
        Input: nums = [-2,1,-3,4,-1,2,1,-5,4]
        Output: 6
        Explanation: The subarray [4,-1,2,1] has the largest 6.

    Example 2:
        Input: nums = [1]
        Output: 1
        Explanation: The subarray [1] has the largest 1.

    Example 3:
        Input: nums = [5,4,-1,7,8]
        Output: 23
        Explanation: The subarray [5,4,-1,7,8] has the largest 23.
    */

    /*
    We can get the number of possible arrays by using:
    n+(n-1)+(n-2)+...+1 => n(n+1)
                            -----
                                2

    This means: (n(n+1)) / 2
    e.g.: Array with 5 elements: (5(5+1)) / 2 = 15

    With n = 5:
        int[] nums = { 5, -2, 3, -8, 2 };
        
        Possible subarrays:
        [5] = 5
        [5, -2] = 3
        [5, -2, 3] = 6
        [5, -2, 3, -8] = -2
        [5, -2, 3, -8, 2] = 0
        [-2] = -2
        [-2, 3] = 1
        [-2, 3, -8] = -7
        [-2, 3, -8, 2] = -5
        [3] = 3
        [3,-8] = -5
        [3,-8, 2] = -3
        [-8] = -8
        [-8, 2] = -6
        [2] = 2

        Subarray with biggest sum: [5, -2, 3] = 6
    */
    public static int MaxSubArray(int[] nums)
    {
        // Naive approach. 
        // O(n^2) time, since the nested loops examine all possible subarrays. Extra space is O(1).
        // It throws "Time Limit Exceeded" in LeetCode.
        // int maxSum = nums[0];
        // for (int i = 0; i < nums.Length; i++)
        // {
        //     int currentSum = 0;
        //     for (int j = i; j < nums.Length; j++)
        //     {
        //         currentSum += nums[j];
        //         if (currentSum > maxSum)
        //         {
        //             maxSum = currentSum;
        //         }
        //     }
        // }

        // O(n) time.
        // Kadane’s algorithm: since it scans the array once. Extra space is O(1).
        int currentSum = nums[0];
        int maxSum = nums[0];
        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] > currentSum + nums[i])
            {
                currentSum = nums[i];
            }
            else
            {
                currentSum += nums[i];
            }

            if (currentSum > maxSum)
            {
                maxSum = currentSum;
            }

            Console.WriteLine("currentSum: " + currentSum);
            Console.WriteLine("maxSum: " + maxSum);
        }

        return maxSum;
    }

    /*
    Another example using Kadane's algorithm.
    Best Time to Buy and Sell Stock.
    The problem consists of finding the maximum possible profit from buying and selling a stock.
    Given this:
        int[] prices = { 10, 7, 9, 8, 14 };
    At first glance, we would buy at $7 and sell at $14, making a profit of $7.

    For this, we will find the max profit, including the max sum and the subarray having the max sum.
    */
    public static void BestTimeToBuyAndSellStock(int[] days)
    {
        int currentSum = days[0];
        int maxSum = days[0];
        int currentStart = 0;
        int bestStart = 0;
        int bestEnd = 0;
        int currentSumMaxProfit = 0;
        int maxSumMaxProfit = 0;

        for (int i = 1; i < days.Length; i++)
        {
            if (days[i] > currentSum + days[i])
            {
                currentSum = days[i];
                currentStart = i;
            }
            else
            {
                currentSum += days[i];
            }

            if (currentSum > maxSum)
            {
                maxSum = currentSum;
                bestStart = currentStart;
                bestEnd = i;
            }

            // Same operations for price Change (variations)
            var priceChange = days[i] - days[i - 1];
            if (priceChange > currentSumMaxProfit + priceChange)
            {
                currentSumMaxProfit = priceChange;
            }
            else
            {
                currentSumMaxProfit += priceChange;
            }

            if (currentSumMaxProfit > maxSumMaxProfit)
            {
                maxSumMaxProfit = currentSumMaxProfit;
            }

            Console.WriteLine("currentSum: " + currentSum);
            Console.WriteLine("maxSum: " + maxSum);
        }

        Console.WriteLine();
        Console.WriteLine($"* Max Sum: {maxSum}");
        Console.Write($"* SubArray having the largest sum: [");
        for (int i = bestStart; i <= bestEnd; i++)
        {
            Console.Write($" {days[i]}");
            if (i < bestEnd)
            {
                Console.Write(", ");
            }
        }

        Console.Write("]");
        Console.WriteLine();
        Console.WriteLine($"* Max Profit: {maxSumMaxProfit}");

    }
}