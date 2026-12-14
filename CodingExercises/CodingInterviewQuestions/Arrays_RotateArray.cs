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
        /*
        O(nk) time: the outer loop runs k - 1 times, and each iteration’s inner loop traverses roughly 
        n elements. Its extra space is O(1).
        If k is treated as a fixed constant, that simplifies to O(n); 
        when k varies with the input, use O(nk).
        */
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

        // Second naive solution. 
        // We can reduce the number of loops using MOD. But this still results in O(n^2)
        /*
        k %= n changes the rotation count to k % n, which is always less than n. 
        Its time is O(n × (k % n)). In the worst case, k % n can be close to n, so this becomes O(n^2).
        */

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

        /*
        O(n) time on average and O(n) extra space.
        Its loops run sequentially—each over the array —so their costs add: O(n) + O(n) + O(n) = O(n).
        The dictionary and rotatedArray each use O(n) space.
        */
        // We use MOD to determine the number of rotations needed
        k %= nums.Length;
        var rotatedArray = new int[nums.Length];
        for (int i = 0; i < nums.Length; i++)
        {
            int destinationIndex = (i + k) % nums.Length; // i.e. (0 + 3) % 7 = 3. Again, the hack is to use MOD.
            rotatedArray[destinationIndex] = nums[i];
        }

        Array.Copy(rotatedArray, nums, nums.Length);
        return nums;
    }
}
