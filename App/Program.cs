//See https://aka.ms/new-console-template for more information
#region ################################## BIG O #####################################################
//CodingExercises.BigO.BigO.BigOScalability();
// CodingExercises.BigO.BigO.TwitterExample();
#endregion

#region ################################## GOOGLE MOCK INTERVIEW #####################################
//var result = CodingExercises.Arrays.Arrays.HasPairWithSum_Sorted([1, 2, 3, 9], 8);
//var result = CodingExercises.Arrays.Arrays.HasPairWithSum_Sorted([1, 2, 4, 4], 8);
//var result = CodingExercises.Arrays.Arrays.HasPairWithSum_Unsorted([1, 2, 3, 9], 8);
// var result = CodingExercises.Arrays.Arrays.HasPairWithSum_Unsorted([1, 2, 3, 5], 8);
// if (result)
// {
//     Console.WriteLine("Found a pair that adds up to the target sum.");
// }
// else
// {
//     Console.WriteLine("No pair found that adds up to the target sum.");
// }
#endregion

#region ################################## ARRAYS EXERCISES - HAS COMMON ITEMS #######################
// var resultCommonItems = CodingExercises.Arrays.Arrays.HasCommonItems_2(["a", "b", "c", "x"], ["z", "y", "i"]);
// if (resultCommonItems)
// {
//     Console.WriteLine("Found common items.");
// }
// else
// {
//     Console.WriteLine("No common items found.");
// }

// var resultCommonItems = CodingExercises.Arrays.Arrays.HasCommonItems_3(["a", "b", "c", "x"], ["x", "y", "i"]);
// if (resultCommonItems)
// {
//     Console.WriteLine("Found common items.");
// }
// else
// {
//     Console.WriteLine("No common items found.");
// }
#endregion

#region ################################## ARRAYS EXERCISES - STATIC ARRAYS ##########################
// var resultArrays = CodingExercises.Arrays.Arrays.Splice(["a", "b", "c", "d"], 2);
// foreach (var item in resultArrays)
// {
//     Console.WriteLine(item);
// }

// var arrayFromScratch = new CodingExercises.Arrays.Arrays.MyArray<object>();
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
#endregion

#region ################################# ARRAYS EXERCISES - MERGE SORTED ARRAYS #####################
// var mergedArrays = CodingExercises.Arrays.Arrays.MergeSortedArrays_Merge2([6, 8, 20, 30, 31], [1, 4, 30]);
// foreach (var item in mergedArrays)
// {
//     Console.Write(item + ", ");
// }
#endregion

#region ################################# ARRAYS EXERCISES - CODING CHALLENGES #######################
// Console.WriteLine("*** TwoSum: ***");
// var result1 = CodingExercises.Arrays.Arrays.TwoSum([3, 3], 6);
// foreach (var item in result1)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** MaxSubArray: ***");
// var result2 = CodingExercises.Arrays.Arrays.MaxSubArray([10, 7, 9, 8, 14]);
// Console.WriteLine(result2);
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** Max Profit: ***");
// CodingExercises.Arrays.Arrays.BestTimeToBuyAndSellStock([10, 7, 9, 8, 14]);
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** Move Zeroes: ***");
// var result3 = CodingExercises.Arrays.Arrays.MoveZeroes([0, 1, 0, 3, 12]);
// foreach (var item in result3)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** Contains Duplicate: ***");
// var result4 = CodingExercises.Arrays.Arrays.ContainsDuplicate([1, 2, 3, 4]);
// Console.WriteLine(result4.ToString());
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** Rotate Array: ***");
// var result5 = CodingExercises.Arrays.Arrays.RotateArray([1, 2, 3, 4, 5, 6, 7], 3);
// foreach (var item in result5)
// {
//     Console.Write(item + ", ");
// }
// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("*** Longest Word: ***");
// var result6 = CodingExercises.Arrays.Arrays.LongestWord_BruteForce_Variant1("$I love programming in CSharp");
// Console.WriteLine($"LongestWord (Brute Force Variant 1): {result6}");
// Console.WriteLine();

// var result7 = CodingExercises.Arrays.Arrays.LongestWord_BruteForce_Variant2("$I love programming in CSharp");
// Console.WriteLine($"LongestWord (Brute Force Variant 2): {result7}");
// Console.WriteLine();

// var result8 = CodingExercises.Arrays.Arrays.LongestWord_Indices("$I love programming in CSharp");
// Console.WriteLine($"LongestWord (Indices): {result8}");
// Console.WriteLine();


// Console.WriteLine();
// Console.WriteLine();
#endregion

#region ################################# HASH EXERCISES #############################################
//Console.WriteLine("*** HASH EXERCISES: ***");
// //var table = new CodingExercises.Hash.Hash.Custom_HashTable(2); // Simulates a collision
// var table = new CodingExercises.Hash.Hash.Custom_HashTable(50);
// table.Set("grapes", 10000);
// table.Set("apples", 54);
// table.Set("oranges", 2);
// var getResult = table.Get("apples");
// Console.WriteLine($"Get result: {getResult}");

// var getKeysResult = table.Keys();
// Console.Write($"GetKeys result: ");
// foreach (var gkr in getKeysResult)
// {
//     Console.Write($"{gkr} ,");
// }

// var naiveResult1 = CodingExercises.Hash.Hash.FirstRecurringCharacter_Naive([2, 5, 1, 2, 3, 5, 1, 2, 4]); // 2
// var naiveResult2 = CodingExercises.Hash.Hash.FirstRecurringCharacter_Naive([2, 1, 1, 2, 3, 5, 1, 2, 4]); // 1
// var naiveResult3 = CodingExercises.Hash.Hash.FirstRecurringCharacter_Naive([2, 3, 4, 5]); // Undefined
// var naiveResult4 = CodingExercises.Hash.Hash.FirstRecurringCharacter_Naive([]); // Undefined
// Console.WriteLine($"FirstRecurringCharacter Naive 1: {(naiveResult1 is not null ? naiveResult1 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 2: {(naiveResult2 is not null ? naiveResult2 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 3: {(naiveResult3 is not null ? naiveResult3 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 4: {(naiveResult4 is not null ? naiveResult4 : "Undefined")}");

// var hashResult1 = CodingExercises.Hash.Hash.FirstRecurringCharacter_WithHash([2, 5, 1, 2, 3, 5, 1, 2, 4]); // 2
// var hashResult2 = CodingExercises.Hash.Hash.FirstRecurringCharacter_WithHash([2, 1, 1, 2, 3, 5, 1, 2, 4]); // 1
// var hashResult3 = CodingExercises.Hash.Hash.FirstRecurringCharacter_WithHash([2, 3, 4, 5]); // Undefined
// var hashResult4 = CodingExercises.Hash.Hash.FirstRecurringCharacter_WithHash([]); // Undefined
// Console.WriteLine($"FirstRecurringCharacter Naive 1: {(hashResult1 is not null ? hashResult1 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 2: {(hashResult2 is not null ? hashResult2 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 3: {(hashResult3 is not null ? hashResult3 : "Undefined")}");
// Console.WriteLine($"FirstRecurringCharacter Naive 4: {(hashResult4 is not null ? hashResult4 : "Undefined")}");
// Console.WriteLine();
// Console.WriteLine();
#endregion

#region ################################# LINKED LISTS EXERCISES #####################################
#region [SINGLY LIKED LISTS]
// Console.WriteLine("*** SINGLY LINKED LISTS: ***");
// var customSinglyLinkedList = new CodingExercises.LinkedLists.LinkedLists.CustomSinglyLinkedList(10); // 10 --> null

// customSinglyLinkedList.Append(5);  // 10 --> 5 --> null
// customSinglyLinkedList.Append(16);  // 10 --> 5 --> 16 --> null
// //customLinkedList.Head!.Next = null; // Not accessible.

// customSinglyLinkedList.Prepend(1); // 1 --> 10 --> 5 --> 16 --> null
// //CodingExercises.LinkedLists.LinkedLists.PrintFullCustomLinkedList(customLinkedList);

// customSinglyLinkedList.Insert(0, 1); // 1 --> 1 --> 10 --> 5 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Insert(1, 1); // 1 --> 1 --> 10 --> 5 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Insert(2, 1); // 1 --> 10 --> 1 --> 5 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Insert(3, 1); // 1 --> 10 --> 5 --> 1 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Insert(4, 1); // 1 --> 10 --> 5 --> 16 --> 1 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Insert(99, 1); // 1 --> 10 --> 5 --> 16 --> 1 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(0); // 10 --> 5 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(1); // 1 --> 5 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(2); // 1 --> 10 --> 16 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(3); // 1 --> 10 --> 5 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(4); // 1 --> 10 --> 5 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Remove(99); // 1 --> 10 --> 5 --> null
// customSinglyLinkedList = CodingExercises.LinkedLists.LinkedLists.ResetCustomSinglyLinkedList();

// customSinglyLinkedList.Reverse(); //16 --> 5 --> 10 --> 1 --> null
// Console.WriteLine();
#endregion

#region [DOUBLY LIKED LISTS]
// Console.WriteLine("*** DOUBLY LINKED LISTS: ***");
// var customDoublyLinkedList = new CodingExercises.LinkedLists.LinkedLists.CustomDoublyLinkedList(10);

// customDoublyLinkedList.Append(5);
// customDoublyLinkedList.Append(16);

// customDoublyLinkedList.Prepend(1);

// customDoublyLinkedList.Insert(1, 99);

// CodingExercises.LinkedLists.LinkedLists.PrintFullCustomDoublyLinkedList(customDoublyLinkedList);
#endregion
#endregion

#region ################################# TIC TAC TOE ################################################
//CodingExercises.Arrays.TicTacToe.Play();
#endregion

#region ################################# STACKS AND QUEUES ##########################################
// Console.WriteLine();
// Console.WriteLine("**** Stack with linked list ****");
// var myStackLinkedList = new CodingExercises.StacksAndQueues.StacksAndQueues.StackWithLinkedList();
// myStackLinkedList.Peek();
// myStackLinkedList.Pop();
// myStackLinkedList.Push(10);
// myStackLinkedList.Push(20);
// myStackLinkedList.Push(30);
// myStackLinkedList.Pop();
// myStackLinkedList.Pop();
// myStackLinkedList.Pop();
// myStackLinkedList.Pop();

// Console.WriteLine();
// Console.WriteLine("**** Stack with arrays ****");
// var myStackArray = new CodingExercises.StacksAndQueues.StacksAndQueues.StackWithArrays();
// myStackArray.Peek();
// myStackArray.Pop();
// myStackArray.Push(10);
// myStackArray.Push(20);
// myStackArray.Push(30);
// myStackArray.Pop();
// myStackArray.Pop();
// myStackArray.Pop();
// myStackArray.Pop();

// Console.WriteLine();
// Console.WriteLine("**** Queues with linked list ****");
// var myQueueLinkedList = new CodingExercises.StacksAndQueues.StacksAndQueues.QueueWithLinkedList();
// myQueueLinkedList.Peek();
// myQueueLinkedList.Dequeue();
// myQueueLinkedList.Enqueue(10);
// myQueueLinkedList.Enqueue(20);
// myQueueLinkedList.Enqueue(30);
// myQueueLinkedList.Dequeue();
// myQueueLinkedList.Dequeue();
// myQueueLinkedList.Dequeue();
// myQueueLinkedList.Dequeue();

// Console.WriteLine();
// Console.WriteLine("**** Queues with stacks ****");
// var myQueueStack = new CodingExercises.StacksAndQueues.StacksAndQueues.QueueWithStack();
// myQueueStack.Peek();
// myQueueStack.Pop();
// myQueueStack.Push(10);
// myQueueStack.Push(20);
// myQueueStack.Push(30);
// myQueueStack.Pop();
// myQueueStack.Pop();
// myQueueStack.Pop();
// myQueueStack.Pop();
#endregion

#region ################################# BINARY TREES ###############################################
// Console.WriteLine();
// Console.WriteLine("**** Binary Search Trees ****");
// var tree = new CodingExercises.Trees.Trees.BinarySearchTree<int>();
// tree.Insert(9);
// tree.Insert(4);
// tree.Insert(6);
// tree.Insert(20);
// tree.Insert(170);
// tree.Insert(15);
// tree.Insert(1);
// tree.PrintCanvas();

// // Console.WriteLine();
// // var node = tree.Lookup(15);
// // tree.PrintNodeJson(node);

// Console.WriteLine();
// tree.Remove(0);
// tree.PrintCanvas();
#endregion

#region ################################# GRAPHS #####################################################
Console.WriteLine();
Console.WriteLine("**** Graphs ****");

var myGraph = new CodingExercises.Graphs.Graphs.Graph<string>();
myGraph.AddVertex("0");
myGraph.AddVertex("1");
myGraph.AddVertex("2");
myGraph.AddVertex("3");
myGraph.AddVertex("4");
myGraph.AddVertex("5");
myGraph.AddVertex("6");
myGraph.AddEdge("0", "1");
myGraph.AddEdge("0", "2");
myGraph.AddEdge("1", "2");
myGraph.AddEdge("1", "3");
myGraph.AddEdge("2", "4");
myGraph.AddEdge("3", "4");
myGraph.AddEdge("4", "5");
myGraph.AddEdge("5", "6");

myGraph.ShowConnections();
/* It should print:
    0 --> 1 | 2
    1 --> 3 | 2 | 0
    2 --> 4 | 1 | 0
    3 --> 1 | 4
    4 --> 3 | 2 | 5
    5 --> 4 | 6
    6 --> 5
*/

#endregion