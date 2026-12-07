namespace CodingExercises.BigO;

public partial class BigO
{
    //private static readonly string[] nemo = ["nemo"];
    // private static readonly string[] everyone = [ "dory", "bruce", "marlin", "gill", "bloat",
    //     "nigel", "squirt", "darla", "hank", "nemo", ];
    //private static readonly string[] largeArray = [.. Enumerable.Repeat("nemo", 100000)];
    //private static readonly int[] boxes = [1, 2, 3, 4, 5];
    private static readonly int[] numbers = [1, 2, 3, 4, 5];

    public static void BigOScalability()
    {
        // FindNemo(largeArray);
        // LogFirstBox(boxes);
        // LogFirstTwoBoxes(boxes);
        //FunChallenge(boxes);
        //LogAllPairsOfArray(boxes);
        PrintAllNumbersThenAllPairSums(numbers);
    }

    public static void FindNemo(string[] array)
    { // Time: O(n) -- scans the array; auxiliary space: O(1) -- uses no additional data structure that grows with n.
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == "nemo")
            {
                Console.WriteLine("Found NEMO!");
            }
        }
    }

    public static void LogFirstBox(int[] boxes)
    { // Big-O => O(1) --> Constant Time
        Console.WriteLine(boxes[0]); // Just grabbing the first item
    }

    public static void LogFirstTwoBoxes(int[] boxes)
    { // Big-O => O(2) --> Constant Time ( O (1))
        Console.WriteLine(boxes[0]); // O(1)
        Console.WriteLine(boxes[1]); // O(1)
    }

    public static int FunChallenge(int[] input)
    {
        var a = 10; // O(1) - it's executed once in the function
        a = 50 + 3; // O(1) - it's executed once in the function

        for (var i = 0; i < input.Length; i++) // O(n) - n is the input
        {
            AnotherFunction(); // O(n) - The call to the function is done for every iteration
            var stranger = true; // O(n) - The assignment is done for every iteration
            a++; // O(n) - The assignment is done for every iteration
        }

        return a; // O(1) - it's executed once in the function
    }
    // 3 steps + n + n + n + n
    // BIG O(3 + 4n)

    public static void AnotherFunction()
    {
    }

    /// <summary>
    /// BIG O(4 + 5n), or BIG O(4 + 7n), if we include the for loop => It turns out to be O(n)
    /// </summary>
    /// <param name="numbers"></param>
    public static void AnotherFunChallenge(int[] numbers)
    {
        var a = 5; // O(1)
        var b = 10; // O(1)
        var c = 50; // O(1)

        for (var i = 0; i < numbers.Length; i++) // O(n)
        {
            var x = i + 1; // O(n)
            var y = i + 2; // O(n)
            var z = i + 3; // O(n)
        }

        for (var j = 0; j < numbers.Length; j++) // O(n)
        {
            var p = j * 2; // O(n)
            var q = j * 2; // O(n)
        }

        var whoAmI = "I don't know"; // O(1)
    }

    /*Rule Book: 
    Rule 1: Worst Case -> Always consider the worst case scenario when analyzing an algorithm's time complexity
            (Nemo at the end of the array).
    Rule 2: Drop the Constants
    Rule 3: Different terms for inputs
    Rule 4: Drop Non-Dominants
    */

    /// <summary>
    /// Rule 2: Drop the Constants
    /// </summary>
    /// <param name="items"></param>
    public static void PrintFirstItemThenFirstHalfThenSayHi100Times(int[] items)
    {
        // BIG O(1 + n/2 + 100) => O(n/2 + 101) => O(n/2).
        // If we remove the constants, we get O(n/2) => O(n).
        // For something like O(2n), we can drop the 2 and it becomes O(n) as well.

        Console.WriteLine(items[0]); // O(1)

        var middleIndex = items.Length / 2; // O(1)
        var index = 0; // O(1)

        while (index < middleIndex) // O(n/2)
        {
            Console.WriteLine(items[index]); // O(n/2)
            index++; // O(n/2)
        }

        for (var i = 0; i < 100; i++) // O(100)
        {
            Console.WriteLine("hi"); // O(100)
        }
    }

    /// <summary>
    /// Rule 3: Different terms for inputs
    /// </summary>
    /// <param name="items"></param>
    /// <param name="otherItems"></param>
    public static void CompressBoxesTwice(int[] boxes, int[] otherBoxes)
    {
        // This is not Big O(n2) => Big(O) because we have two different inputs. We have to use different terms for each input.
        // So this becomes Big O(n + m) => Linear Time, where n is the length of boxes and m is the length of otherBoxes.

        foreach (var box in boxes) // O(n)
        {
            Console.WriteLine(box); // O(n)
        }

        foreach (var otherBox in otherBoxes) // O(m)
        {
            Console.WriteLine(otherBox); // O(m)
        }
    }

    // Log all pairs of array
    public static void LogAllPairsOfArray(int[] boxes)
    {
        // This is Big O(n2) or Big O(n ^ 2) => Quadratic Time, because we have a nested loop.
        for (var i = 0; i < boxes.Length; i++) // O(n)
        {
            for (var j = 0; j < boxes.Length; j++) // O(n)
            {
                Console.WriteLine($"{boxes[i]}, {boxes[j]}"); // O(n2)
            }
        }
    }

    /// <summary>
    /// Rule 4: Drop Non-Dominants
    /// </summary>
    /// <param name="numbers"></param>
    public static void PrintAllNumbersThenAllPairSums(int[] numbers)
    {
        // This is Big O(n + n2) => We drop the non-dominant term, which is O(n), and we are left with O(n2).
        // O(n2) => Quadratic Time, because we have a nested loop.
        // If we have a function that is O(x^2 + 3x + 100 + x/2), we drop the non-dominant terms and we are left with O(x^2).
        // A third nested loop would make it O(n^3) => Cubic Time, and so on.

        Console.WriteLine("These are the numbers:"); // O(1)

        foreach (var number in numbers) // O(n)
        {
            Console.WriteLine(number); // O(n)
        }

        Console.WriteLine("And these are their sums:"); // O(1)

        for (var i = 0; i < numbers.Length; i++) // O(n)
        {
            for (var j = 0; j < numbers.Length; j++) // O(n)
            {
                Console.WriteLine(numbers[i] + numbers[j]); // O(n2)
            }
        }
    }

    /// <summary>
    /// Big O(n!) => Factorial Time. Adding a loop for every element, or we have a recursive function that calls itself n times.
    /// </summary>
    /// <param name="n"></param>
    private static void NFacRuntimeFunction(int n)
    {
        for (var i = 0; i < n; i++)
        {
            NFacRuntimeFunction(n - 1);
        }
    }

    /// <summary>
    /// Space Complexity: How much memory an algorithm uses in relation to the input size.
    /// </summary>
    /// <param name="numbers"></param>
    public static void PrintAllNumbers(int[] numbers)
    {
        // This is O(n) => Linear Space Complexity, because we are creating an array of the same size as the input.
        var newNumbers = new int[numbers.Length]; // O(n)

        for (var i = 0; i < numbers.Length; i++) // O(n)
        {
            newNumbers[i] = numbers[i]; // O(n)
        }

        Console.WriteLine(newNumbers); // O(1)
    }

    // More space complexity examples:
    public static void PrintAllNumbersThenAllPairSumsSpaceComplexity(int[] numbers)
    {
        // This is O(n^2) => Quadratic Space Complexity, because we are creating a 2D array of the same size as the input.
        var newNumbers = new int[numbers.Length, numbers.Length]; // O(n^2)

        for (var i = 0; i < numbers.Length; i++) // O(n)
        {
            for (var j = 0; j < numbers.Length; j++) // O(n)
            {
                newNumbers[i, j] = numbers[i] + numbers[j]; // O(n^2)
            }
        }

        Console.WriteLine(newNumbers); // O(1)
    }


}