using System;
using System.Collections;
using System.IO.Pipes;

namespace CodingExercises.CodingInterviewQuestions;

public partial class Arrays
{
    /*
    Two Sum - Easy

    You are given an array of integers nums and an integer target, return indices of the two numbers such that they add up
    to target.

    You may assume that each input would have exactly one solution, and you may not use the same element twice.

    You can return the answer in any order.
   
    * Example 1:
    Input:
        int[] nums = new int[] { 2, 7, 11, 15 };
        int target = 9;
    Output: 
        [0,1]

    Explanation:
    The sum of nums[0] and nums[1] is 2 + 7 = 9, which equals the target. Therefore, the indices [0, 1] are returned.

    * Example 2:
    Input:
        int[] nums = new int[] { 3, 2, 4 };
        int target = 6;
    Output:
        [1,2]

    Explanation:
    The sum of nums[1] and nums[2] is 2 + 4 = 6, which equals the target. Therefore, the indices [1, 2] are returned.

    Example 3:
    Input:
        int[] nums = new int[] { 3, 3 };
        int target = 6;
    Output:
        [0,1]

    Explanation:
    The sum of nums[0] and nums[1] is 3 + 3 = 6, which equals the target. Therefore, the indices [0, 1] are returned.
    

    Constraints:
        * 2 <= nums.length <= 10^4
        * -10^9 <= nums[i] <= 10^9
        * -10^9 <= target <= 10^9
        * Only one valid answer exists.
    
    Follow-up: Can you come up with an algorithm that is less than O(n2) time complexity?
    */

    public static int[] TwoSum(int[] nums, int target)
    {
        // Naive implementation. O(n^2)
        // for (int i = 0; i < nums.Length - 1; i++)
        // {
        //     for (int j = i + 1; j < nums.Length; j++)
        //     {
        //         if (nums[i] + nums[j] == target)
        //         {
        //             return [i, j];
        //         }
        //     }
        // }

        // throw new InvalidOperationException("Invalid Operation");

        // With Dictionary -> O(n). It iterates the array only once,
        // and for each value uses TryGetValue to check if a complement is on the dictionary.
        // The lookups and insertions are O(1).
        // Space complexity is now O(n), though, because it can store up to 1 element for each
        // item.
        // One problem with this approach is the chance of Hash colision, that may degrade the solution
        // to O(n^2).
        var seenNumbers = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            var currentValue = nums[i];
            var complement = target - currentValue;

            if (seenNumbers.TryGetValue(complement, out int complementIndex))
            {
                return [complementIndex, i];
            }

            seenNumbers.TryAdd(currentValue, i);
        }

        throw new InvalidOperationException("Invalid Operation");
    }
}
