// See https://aka.ms/new-console-template for more information
//CodingExercises.BigO.BigOScalability();
//CodingExercises.BigO.BigO.TwitterExample();

//var result = CodingExercises.CodingInterviewQuestions.GoogleInterviewExamples.HasPairWithSumSorted([1, 2, 3, 9], 8);
//var result = CodingExercises.CodingInterviewQuestions.GoogleInterviewExamples.HasPairWithSum([1, 2, 4, 4], 8);
//var result = CodingExercises.CodingInterviewQuestions.GoogleInterviewExamples.HasPairWithSumUnsorted([1, 2, 3, 9], 8);
// var result = CodingExercises.CodingInterviewQuestions.GoogleInterviewExamples.HasPairWithSumUnsorted([1, 2, 3, 5], 8);
// if (result)
// {
//     Console.WriteLine("Found a pair that adds up to the target sum.");
// }
// else
// {
//     Console.WriteLine("No pair found that adds up to the target sum.");
// }


// var resultCommonItems = CodingExercises.CodingInterviewQuestions.CodingExercises.HasCommonItems2(["a", "b", "c", "x"], ["z", "y", "i"]);
// if (resultCommonItems)
// {
//     Console.WriteLine("Found common items.");
// }
// else
// {
//     Console.WriteLine("No common items found.");
// }

// var resultCommonItems = CodingExercises.CodingInterviewQuestions.CodingExercises.HasCommonItems3(["a", "b", "c", "x"], ["x", "y", "i"]);
// if (resultCommonItems)
// {
//     Console.WriteLine("Found common items.");
// }
// else
// {
//     Console.WriteLine("No common items found.");
// }

// var resultArrays = CodingExercises.Arrays.StaticArrays.Splice(["a", "b", "c", "d"], 2);
// foreach (var item in resultArrays)
// {
//     Console.WriteLine(item);
// }

// var arrayFromScratch = new CodingExercises.Arrays.ArrayFromScratch.MyArray<object>();
// arrayFromScratch.Push("Hi");
// arrayFromScratch.Push("You");
// arrayFromScratch.Push("!");

// if (arrayFromScratch.TryPop(out var item))
//     Console.WriteLine(item + " got deleted.");
// else
//     Console.WriteLine("Array is empty");

// if (arrayFromScratch.TryGet(0, out var value))
// {
//     Console.WriteLine(value ?? "null");
// }
// else
// {
//     Console.WriteLine("Index is out of range");
// }

// arrayFromScratch.Print();

// if (arrayFromScratch.TryPop(out var item2))
//     Console.WriteLine(item2 + " got deleted.");
// else
//     Console.WriteLine("Array is empty");

// arrayFromScratch.Delete(1);

// arrayFromScratch.Print();
// ######################################

// ######### MERGE SORTED ARRAYS ########
// var mergedArrays = CodingExercises.CodingInterviewQuestions.MergeSortedArrays.Merge2([6, 8, 20, 30, 31], [1, 4, 30]);
// foreach (var item in mergedArrays)
// {
//     Console.Write(item + ", ");
// }

// ######### ARRAYS CODING CHALLENGES ########
// var result1 = CodingExercises.CodingInterviewQuestions.Arrays.TwoSum([3, 3], 6);
// Console.WriteLine("*** TwoSum: ***");
// foreach (var item in result1)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

// var result2 = CodingExercises.CodingInterviewQuestions.Arrays.MaxSubArray([10, 7, 9, 8, 14]);
// Console.WriteLine("*** MaxSubArray: ***");
// Console.WriteLine(result2);
// Console.WriteLine();
// Console.WriteLine();

// var result3 = CodingExercises.CodingInterviewQuestions.Arrays.MoveZeroes([0, 1, 0, 3, 12]);
// Console.WriteLine("*** Move Zeroes: ***");
// foreach (var item in result3)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

// var result4 = CodingExercises.CodingInterviewQuestions.Arrays.ContainsDuplicate([1, 2, 3, 4]);
// Console.WriteLine("*** Contains Duplicate: ***");
// Console.WriteLine(result4.ToString());
// Console.WriteLine();
// Console.WriteLine();

// var result5 = CodingExercises.CodingInterviewQuestions.Arrays.RotateArray([1, 2, 3, 4, 5, 6, 7], 3);
// Console.WriteLine("*** Rotate Array: ***");
// foreach (var item in result5)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

var result6 = CodingExercises.CodingInterviewQuestions.Arrays.LongestWord_BruteForce_Variant1("$I love programming in CSharp");
Console.WriteLine("*** Longest Word: ***");
Console.WriteLine($"LongestWord (Brute Force Variant 1): {result6}");
Console.WriteLine();

var result7 = CodingExercises.CodingInterviewQuestions.Arrays.LongestWord_BruteForce_Variant2("$I love programming in CSharp");
Console.WriteLine($"LongestWord (Brute Force Variant 2): {result7}");
Console.WriteLine();

var result8 = CodingExercises.CodingInterviewQuestions.Arrays.LongestWord_Indices("$I love programming in CSharp");
Console.WriteLine($"LongestWord (Indices): {result8}");
Console.WriteLine();


Console.WriteLine();
Console.WriteLine();