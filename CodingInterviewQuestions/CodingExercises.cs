namespace CodingExercises.CodingInterviewQuestions;

public class CodingExercises
{
    // Given 2 arrays, create a function that let's a user know (true/false) whether these two arrays contain any common items
    // For Example:
    // const array1 = ['a', 'b', 'c', 'x'];
    // const array2 = ['z', 'y', 'i'];
    // should return false.
    // -------------
    // const array1 = ['a', 'b', 'c', 'x'];
    // const array2 = ['z', 'y', 'x'];
    // should return true.

    // 2 parameters - arrays - no size limit
    // return true or false

    // With 2 nested for loops and 2 different arrays that could be of different sizes, we will have O(a * b) in the worst-case.
    //  That is inefficient, and we want to avoid that.
    // Big O(a * b)
    public static bool HasCommonItemsNestedLoops(string[] array1, string[] array2)
    {
        for (int i = 0; i < array1.Length; i++)
        {
            for (int j = 0; j < array2.Length; j++)
            {
                if (array1[i] == array2[j])
                {
                    return true;
                }
            }
        }

        return false;
    }

    /*
    Another solution is to convert array1 and array2 into an object (or dictionary) and then check if any of the items in array2
    exist in that object. This will reduce the time complexity to O(a + b) in the worst-case.
    Something like:
    array1 ==> obj { a: true, b: true, c: true, x: true }
    Then we can check if any of the items in array2 exist in that object.
    array2[index] === obj.properties
    */

    // Big O(a + b) - Time complexity
    // O(a) - Space complexity
    public static bool HasCommonItems2(string[] array1, string[] array2)
    {
        // loop through first array and create object where properties === items in the array
        var map = new Dictionary<string, bool>();

        // We can create a method to create the map from the first array 
        // (e.g. CreateMapFromArray(array1)) to make the code more readable and reusable.
        for (int i = 0; i < array1.Length; i++)
        {
            if (!map.ContainsKey(array1[i]))
            {
                map[array1[i]] = true;
            }
        }

        // loop through second array and check if item in second array exists on created object.
        // We can create a method to check if any item in the second array exists in the map
        // (e.g. CheckIfAnyItemExistsInMap(array2, map)) to make the code more readable and reusable.
        for (int j = 0; j < array2.Length; j++)
        {
            if (map.ContainsKey(array2[j]))
            {
                return true;
            }
        }

        return false;
    }

    // We can make the code for Big O(a + b) more readable, similar to Javascript's `some` method, by using LINQ in C#.
    // Big O(a + b)
    // O(a) - Space complexity
    public static bool HasCommonItems3(string[] array1, string[] array2)
    {
        var map = new HashSet<string>(array1);

        return array2.Any(item => map.Contains(item));
    }

    /*
    HasCommonItems3 is already the usual fast approach for unsorted arrays: O(a + b) expected time.
    We can improve its space usage by building the set from the smaller array, rather than always array1.
    That changes extra space from O(a) to O(min(a, b)), but the time complexity remains O(a + b) in the worst case.

    An empty-array check also avoids building a set when the answer is already known to be false.
    */
}