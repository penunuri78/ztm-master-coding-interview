using System;

namespace CodingExercises.Hash;

public partial class Hash
{
    /*
    This is a Google Interview question.

    Given an array [2,5,1,2,3,5,1,2,4]
    It should return 2

    Given an array [2,1,1,2,3,5,1,2,4]
    It should return 1

    Given an array [2,3,4,5]
    It should return undefined
    */


    /*
    Naive implementation.
    Two loops: O(n^2).
    */
    public static int? FirstRecurringCharacter_Naive(int[] nums)
    {
        int maxIterations = 0;
        int? number = null;
        for (int i = 0; i < nums.Length; i++)
        {
            int currentIterations = 0;
            for (int j = i + 1; j < nums.Length; j++)
            {
                currentIterations++;

                if (nums[i] == nums[j])
                {
                    if (maxIterations == 0 || currentIterations < maxIterations)
                    {
                        number = nums[i];
                        maxIterations = currentIterations;
                    }

                    break;
                }
            }
        }

        return number.HasValue ? number.Value : null;
    }

    /*
    Using a Hash.
    Time: O(n) — one pass through the array, with O(1) average dictionary operations.
    Space: O(n) — in the worst case, every number is unique.
    */
    public static int? FirstRecurringCharacter_WithHash(int[] nums)
    {
        var charactersSeen = new HashSet<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (!charactersSeen.TryGetValue(nums[i], out int _))
            {
                charactersSeen.Add(nums[i]);
            }
            else
            {
                return nums[i];
            }
        }

        return null;
    }
}
