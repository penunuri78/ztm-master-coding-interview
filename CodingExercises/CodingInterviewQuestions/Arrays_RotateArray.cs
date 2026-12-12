using System;

namespace CodingExercises.CodingInterviewQuestions;

public partial class Arrays
{
    public static int[] RotateArray(int[] nums, int k)
    {
        /*
        *** Rotate Array ***

        Given an integer array nums, rotate the array to the right by k steps, where k is non-negative.       

        Example 1:
            Input: nums = [1,2,3,4,5,6,7], k = 3
            Output: [5,6,7,1,2,3,4]
            Explanation:
            rotate 1 steps to the right: [7,1,2,3,4,5,6]
            rotate 2 steps to the right: [6,7,1,2,3,4,5]
            rotate 3 steps to the right: [5,6,7,1,2,3,4]

        Example 2:
            Input: nums = [-1,-100,3,99], k = 2
            Output: [3,99,-1,-100]
            Explanation: 
            rotate 1 steps to the right: [99,-1,-100,3]
            rotate 2 steps to the right: [3,99,-1,-100]       

        Constraints:
            1 <= nums.length <= 10^5
            -2^31 <= nums[i] <= 2^31 - 1
            0 <= k <= 10^5

        */

        // Naive Implementation
        // var previousValue = nums[0];
        // for (int r = 0; r < k - 1; r++)
        // {
        //     nums[0] = nums[nums.Length - 1];

        //     for (int i = 1; i < nums.Length; i++)
        //     {
        //         var currentValue = nums[i];
        //         nums[i] = previousValue;
        //         previousValue = currentValue;
        //     }

        //     previousValue = nums[0];
        // }

        // Second naive solution. Even when we reduce the number of loops using MOD, we still have O(n^2).
        // var previousValue = nums[0];
        // We use MOD to determine the number of rotations needed
        // k %= nums.Length;
        // for (int r = 0; r < k; r++)
        // {
        //     nums[0] = nums[nums.Length - 1];

        //     for (int i = 1; i < nums.Length; i++)
        //     {
        //         var currentValue = nums[i];
        //         nums[i] = previousValue;
        //         previousValue = currentValue;
        //     }

        //     previousValue = nums[0];
        // }

        // We use MOD to determine the number of rotations needed
        k %= nums.Length;
        var expectedDestinationDictionary = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int destinationIndex = (i + k) % nums.Length; // i.e. (0 + 3) % 7 = 3. Again, the hack is to use MOD.
            //var currentValue = nums[i];
            //nums[i] = nums[destinationIndex];
            nums[destinationIndex] = nums[i];
            expectedDestinationDictionary.Add(i, destinationIndex);
        }

        var rotatedArray = new int[nums.Length];
        foreach (var kvp in expectedDestinationDictionary)
        {
            rotatedArray[kvp.Value] = nums[kvp.Key];
        }

        //return rotatedArray;

        // LeetCode does not allow to return rotatedArray.
        // This is just a hack.
        for (int i = 0; i < nums.Length; i++)
        {
            expectedDestinationDictionary.TryGetValue(i, out int destinationIndex);
            nums[i] = nums[destinationIndex];
        }
        return nums;

    }
}
