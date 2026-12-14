using System;

namespace CodingExercises.CodingInterviewQuestions;

public partial class Arrays
{
    /*
    *** Contains Duplicate ***
    
    Given an integer array nums, return true if any value appears at least twice in the array, and return false if every element is distinct.

    Example 1:
        Input: nums = [1,2,3,1]
        Output: true
        Explanation: The element 1 occurs at the indices 0 and 3.

    Example 2:
        Input: nums = [1,2,3,4]
        Output: false
        Explanation: All elements are distinct.

    Example 3:
    Input: nums = [1,1,1,3,3,4,3,2,4,2]
    Output: true

    Constraints:
        1 <= nums.length <= 10^5
        -10^9 <= nums[i] <= 10^9
    */
    public static bool ContainsDuplicate(int[] nums)
    {

        // Naive implementation. O(n^2).
        // for (int i = 0; i < nums.Length; i++)
        // {
        //     var currentValue = nums[i];
        //     for (int j = i + 1; j < nums.Length; j++)
        //     {
        //         if (currentValue == nums[j])
        //         {
        //             return true;
        //         }
        //     }
        // }

        // return false;

        //O(n) time on average and O(n) extra space.
        // It scans the array once. Each HashSet lookup and insertion is O(1) on average,
        // and the set can store up to n distinct values. It may return early when it finds a duplicate.
        var visitedElements = new HashSet<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (visitedElements.TryGetValue(nums[i], out int visitedValue))
            {
                return true;
            }

            visitedElements.Add(nums[i]);

        }

        return false;
    }
}
