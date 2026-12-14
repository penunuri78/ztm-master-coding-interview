namespace CodingExercises.Arrays;

public partial class Arrays
{
    // My implementation. Naive. It's O(n) time complexity and O(n) space complexity.
    //  It creates a new string in memory.
    public static string ReverseString_Reverse1(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        var reversed = new char[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            reversed[i] = input[input.Length - 1 - i];
        }

        return new string(reversed);
    }

    // Alternative implementation using built-in methods. It's O(n) time complexity and O(n) space complexity.
    public static string ReverseString_Reverse2(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        char[] charArray = input.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    // Another alternative implementation using LINQ. It's O(n) time complexity and O(n) space complexity.
    public static string ReverseString_Reverse3(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        return new string(input.Reverse().ToArray());
    }

    // In-place reversal using a character array. It's O(n) time complexity and O(n) space complexity.
    public static string ReverseString_ReverseInPlace(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        char[] charArray = input.ToCharArray();
        int left = 0;
        int right = charArray.Length - 1;

        while (left < right)
        {
            // Swap characters
            char temp = charArray[left];
            charArray[left] = charArray[right];
            charArray[right] = temp;

            left++;
            right--;
        }

        return new string(charArray);
    }

    // Recursive implementation. It's O(n) time complexity and O(n) space complexity due to the call stack.
    // We should avoid using this implementation. 
    // Slicing and concatenating strings at every recursive step can make it O(n²) time, with O(n) call-stack space.
    public static string ReverseString_ReverseRecursive(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        if (input.Length == 1)
        {
            return input;
        }

        return input[^1] + ReverseString_ReverseRecursive(input[..^1]);
    }
}
