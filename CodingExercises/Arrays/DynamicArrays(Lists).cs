using System;

namespace CodingExercises.Arrays;

public class DynamicArrays_Lists
{
    /*
    * Fixed-length array:
        int[] numbers = new int[3]; => Its length stays 3, though you can change its elements.
    * Resizable collection:
        List<int> numbers = new() { 1, 2, 3 }; => Use `numbers.Add(4)` or `numbers.Remove(2)` to change its size.
    */

    public static List<int> Push(List<int> numbers, int newNumber)
    {
        // Add a new number to the end of the list
        numbers.Add(newNumber);
        return numbers;
    }
}
