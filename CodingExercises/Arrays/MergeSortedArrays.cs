using System;

namespace CodingExercises.Arrays;

public partial class Arrays
{
    /*
    Given two sorted arrays, merge them into a single sorted array.
    Example:
    Input: ([1, 3, 4, 31], [4, 6, 30])
    Output: [1, 3, 4, 4, 6, 30, 31]
    */

    /* My implementation. Naive. 
    O(n + m) time (different inputs different variables), where n and m are the lengths of the two arrays.
    When both arrays were nonempty, the loop ran n + m times and copied one element per iteration.

    It used O(n + m) space for the result array and O(1) auxiliary space beyond that array. 
    The rewrite kept the same Big O and simplified how the remaining elements are copied.
    */
    public static int[] MergeSortedArrays_Merge1(int[] array1, int[] array2)
    {
        int[] mergedArray = new int[array1.Length + array2.Length];

        // Checks
        if (array1.Length == 0 && array2.Length == 0)
        {
            throw new Exception("Arrays must have values.");
        }

        if (array1.Length == 0)
        {
            return array2;
        }

        if (array2.Length == 0)
        {
            return array1;
        }

        int array1Index = 0;
        int array2Index = 0;
        int i = 0;
        while (i < (array1.Length + array2.Length))
        {
            if (array1Index == array1.Length)
            {
                mergedArray[i] = array2[array2Index];
                array2Index++;
                i++;
                continue;
            }

            if (array2Index == array2.Length)
            {
                mergedArray[i] = array1[array1Index];
                array1Index++;
                i++;
                continue;
            }

            int array1Item = array1[array1Index];
            int array2Item = array2[array2Index];

            if (array1Item <= array2Item)
            {
                mergedArray[i] = array1Item;
                array1Index++;
            }
            else
            {
                mergedArray[i] = array2Item;
                array2Index++;
            }

            i++;
        }

        return mergedArray;
    }

    // A better implementation would be:
    // Time: O(n + m), Space: O(n + m), where n and m are the input lengths.
    public static int[] MergeSortedArrays_Merge2(int[] array1, int[] array2)
    {
        if (array1.Length == 0 && array2.Length == 0)
        {
            throw new Exception("Arrays must have values.");
        }

        int[] mergedArray = new int[array1.Length + array2.Length];
        int array1Index = 0;
        int array2Index = 0;
        int mergedIndex = 0;

        while (array1Index < array1.Length && array2Index < array2.Length)
        {
            if (array1[array1Index] <= array2[array2Index])
            {
                mergedArray[mergedIndex++] = array1[array1Index++];
            }
            else
            {
                mergedArray[mergedIndex++] = array2[array2Index++];
            }
        }

        /*
        With built-in methods.
        Array.Copy(array1, array1Index, mergedArray, mergedIndex, array1.Length - array1Index) means:
            Start at array1Index in array1 and copy every remaining element into mergedArray, starting at mergedIndex.
            The last argument is the number of elements left to copy. 
            For example, if array1 has 5 elements and array1Index is 3, it copies the 2 elements at indexes 3 and 4.
        */
        // Array.Copy(array1, array1Index, mergedArray, mergedIndex, array1.Length - array1Index);
        // mergedIndex += array1.Length - array1Index;
        // Array.Copy(array2, array2Index, mergedArray, mergedIndex, array2.Length - array2Index);

        // With raw code
        while (array1Index < array1.Length)
        {
            mergedArray[mergedIndex] = array1[array1Index];
            array1Index++;
            mergedIndex++;
        }

        while (array2Index < array2.Length)
        {
            mergedArray[mergedIndex] = array2[array2Index];
            array2Index++;
            mergedIndex++;
        }

        return mergedArray;
    }
}
