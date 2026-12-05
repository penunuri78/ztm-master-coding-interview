namespace CodingExercises.CodingInterviewQuestions;

public partial class GoogleInterviewExamples
{
    /*
    Given an array of integers, return true if there are two numbers that add up to a specific target sum.
    This is a common interview question and can be solved in O(n) time using a hash set to track complements.
    
    [1, 2, 3, 9], target sum = 8 => false
    [1, 2, 4, 4], target sum = 8 => true
    */

    /*
    First, assume the array is sorted.

    The naive solution is to use two nested loops to check every pair of numbers. This would take O(n^2) time, which is inefficient.

    Instead, we can use a two-pointer approach to find a pair that adds up to the target sum in O(n) time and O(1) space.
        * left starts at the smallest value.
        * right starts at the largest value.
    
    The key is how the algorithm decides which pointer to move:
        * If the pair’s sum is too small, move `left` right to try a larger value. 
          The current smallest value can’t make the target even when paired with the largest value.
        * If the sum is too large, move `right` left to try a smaller value. 
          The current largest value is too big even when paired with the smallest.
        * If the sum matches, return true.

    For [1, 2, 3, 9], target 8:
    ```
    1 + 9 = 10  // too large; move right left
    1 + 3 = 4   // too small; move left right
    2 + 3 = 5   // too small; move left right
    ```
    The pointers meet, so there’s no pair and the method returns false. 
    They stop when they meet because a number can’t pair with itself; the pair must use two different array elements.

    The loop takes O(n) time and uses O(1) extra space. But if the data isn’t sorted, the pointer decisions aren’t reliable. 
    Sorting it first takes O(n log n) time.
    */
    public static bool HasPairWithSumSorted(int[] data, int sum)
    {
        int low = 0;
        int high = data.Length - 1;

        while (low < high)
        {
            int currentSum = data[low] + data[high];

            if (currentSum == sum)
            {
                return true;
            }
            else if (currentSum < sum)
            {
                low++;
            }
            else
            {
                high--;
            }
        }

        return false;
    }

    /*
    Now assume the array is unsorted. We can use a HashSet to track the complements we need to find.
    
    What the HashSet stores:
    It stores the complements we still need to find. For a value `value`, its complement is `sum - value`.

    * With [1, 2, 3, 9] and sum 8:

        See 1: need 7, so store 7.
        See 2: need 6, so store 6.
        See 3: need 5, so store 5.
        See 9: 9 isn’t in the set. The loop ends, so return false.

    * With [1, 2, 4, 4] and sum 8:

        - The first 4 needs another 4, so store 4.
        - The second 4 finds 4 in the set, so return true.
    
    The check happens before adding the current value’s complement, so a number can’t pair with itself unless it appears twice.

    A HashSet<int> uses hashing to make `Contains` and `Add` fast on average. This makes the algorithm O(n) time on average,
    with O(n) extra space.
    */
    public static bool HasPairWithSumUnsorted(IEnumerable<int> data, int sum)
    {
        var complements = new HashSet<int>();

        foreach (var value in data)
        {
            if (complements.Contains(value))
            {
                return true;
            }

            complements.Add(sum - value);
        }

        return false;
    }
}