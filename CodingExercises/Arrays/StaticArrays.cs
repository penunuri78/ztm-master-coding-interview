namespace CodingExercises.Arrays;

public partial class Arrays
{
    /*
    private static readonly string[] strings = ["a", "b", "c", "d"];
    4 items * 4 shells = 16 bytes of storage

    *1. lookup
        strings[2] =>   In C#, this will be O(1) because we are accessing the element directly by its index, 
                        and we are not iterating through the array.

    * 2. push
        In javascript, we can use the push method to add an item to the end of an array.
            strings.push("e"); =>   This will be O(1) because we are adding an item to the end of the array, 
                                    and we are not shifting any items in the array.
        
        In C#, we cannot use the push method because arrays are of fixed size and cannot be resized.
        Instead, we can create a new array with a larger size and copy the elements from the old array to the new array, 
        and then add the new element to the end of the new array.
        This  will be O(n) because we are creating a new array and copying the elements from the old array to the new array,
        and then adding the new element to the end of the new array.
    */
    public static string[] Push(string[] strings)
    {
        // push "e" to the end of the array
        // strings[4] = "e"; // This will throw an error because the array is of fixed size and cannot be resized.
        // Instead, we can create a new array with a larger size and copy the elements from
        // the old array to the new array, and then add the new element to the end of the new array.
        var newStrings = new string[strings.Length + 1];
        for (int i = 0; i < strings.Length; i++)
        {
            newStrings[i] = strings[i];
        }

        newStrings[newStrings.Length - 1] = "e";
        return newStrings;
    }

    /*
    * 3. pop
        In javascript, we can use the pop method to remove an item from the end of an array.
            strings.pop(); =>   This will be O(1) because we are removing an item from the end of the array, 
                                and we are not shifting any items in the array.
        
        In C#, we cannot use the pop method because arrays are of fixed size and cannot be resized.
        Instead, we can create a new array with a smaller size and copy the elements from the old array to the new array,
        and then return the new array.
        This  will be O(n) because we are creating a new array and copying the elements from the old array to the new array,
        and then returning the new array.
    */

    public static string[] Pop(string[] strings)
    {
        // pop the last item from the array
        // strings[strings.Length - 1] = null; // This will throw an error because the array is of fixed size and cannot be resized.
        // Instead, we can create a new array with a smaller size and copy the elements from
        // the old array to the new array, and then return the new array.
        var newStrings = new string[strings.Length - 1];
        for (int i = 0; i < newStrings.Length; i++)
        {
            newStrings[i] = strings[i];
        }

        return newStrings;
    }

    /*
    4. unshift
        In javascript, we can use the unshift method to add an item to the beginning of an array.
            strings.unshift("z"); =>   This will be O(n) because we are adding an item to the beginning of the array, 
                                        and we are shifting all the items in the array to the right.
        
        In C#, we cannot use the unshift method because arrays are of fixed size and cannot be resized.
        Instead, we can create a new array with a larger size and copy the elements from the old array to the new array,
        and then add the new element to the beginning of the new array.
        This  will be O(n) because we are creating a new array and copying the elements from the old array to the new array,
        and then adding the new element to the beginning of the new array.
    */
    public static string[] Unshift(string[] strings, string newElement)
    {
        // unshift "z" to the beginning of the array
        // strings[0] = "z"; // This will throw an error because the array is of fixed size and cannot be resized.
        // Instead, we can create a new array with a larger size and copy the elements from
        // the old array to the new array, and then add the new element to the beginning of the new array.
        var newStrings = new string[strings.Length + 1];
        newStrings[0] = newElement;
        for (int i = 0; i < strings.Length; i++)
        {
            newStrings[i + 1] = strings[i];
        }

        return newStrings;
    }

    /*
    5. splice
        In javascript, we can use the splice method to remove an item from the middle of an array.
            strings.splice(2, 1); =>   This will be O(n) because we are removing an item from the middle of the array, 
                                        and we are shifting all the items in the array to the left.
        
        In C#, we cannot use the splice method because arrays are of fixed size and cannot be resized.
        Instead, we can create a new array with a smaller size and copy the elements from the old array to the new array,
        and then return the new array.
        This  will be O(n) because we are creating a new array and copying the elements from the old array to the new array,
        and then returning the new array.        
    */


    /*
    In the method below, given strings = ["a", "b", "c", "d"], we can have the following scenarios:
    1. var result = Splice(strings, 2); => ["a", "b"]
    2. var result = Splice(strings, 2, 0); => [ "a", "b", "c", "d" ]
    3. var result = Splice(strings, 2, 0, "x"); => [ "a", "b", "x", "c", "d" ]
    4. var result = Splice(strings, 2, 1); => [ "a", "b", "d" ]
    5. var result = Splice(strings, 2, 1, "x"); => [ "a", "b", "x", "d" ]
    6. var result = Splice(strings, 2, 2); => [ "a", "b" ]
    7. var result = Splice(strings, 2, 2, "x"); => [ "a", "b", "x" ]
    8. var result = Splice(strings, 0, 1); => [ "b", "c", "d" ]
    9. var result = Splice(strings, 0, 1, "x"); => [ "x", "b", "c", "d" ]
    10. var result = Splice(strings, 0, 2); => [ "c", "d" ]
    11. var result = Splice(strings, 0, 2, "x"); => [ "x", "c", "d" ]
    12. var result = Splice(strings, 0, 3); => [ "d" ]
    13. var result = Splice(strings, 0, 3, "x"); => [ "x", "d" ]
    14. var result = Splice(strings, 0, 4); => []
    15. var result = Splice(strings, 0, 4, "x"); => [ "x" ]
    ... and so on. The method should handle all these scenarios and return the correct result.
    The method should also handle cases where the index is out of bounds, or the count is
    greater than the number of elements in the array, or the count is negative, or the newElement is null.
    */
    public static string[] Splice(string[] strings, int index)
    {
        return Splice(strings, index, strings.Length - index);
    }

    public static string[] Splice(string[] strings, int index, int count, string? newElement = null)
    {
        if (index < 0 || index > strings.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of bounds.");
        }

        if (count < 0 || count > strings.Length - index)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count is out of bounds.");
        }

        var newSize = strings.Length - count + (newElement != null ? 1 : 0);
        var newStrings = new string[newSize];

        // Copy elements before the index
        for (int i = 0; i < index; i++)
        {
            newStrings[i] = strings[i];
        }

        // Insert new element if provided
        if (newElement != null)
        {
            newStrings[index] = newElement;
            index++;
        }

        // Copy elements after the removed section
        for (int i = index; i < newSize; i++)
        {
            newStrings[i] = strings[i - (newElement != null ? 1 : 0) + count];
        }

        return newStrings;
    }
}