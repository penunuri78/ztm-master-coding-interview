using System;
using System.ComponentModel;

namespace CodingExercises.LinkedLists;

public partial class LinkedLists
{
    public class CustomDoublyLinkedList
    {
        public class Node
        {
            public int Value { get; }
            public Node? Previous { get; internal set; }
            public Node? Next { get; internal set; }

            public Node(int value)
            {
                Value = value;
                Previous = null;
                Next = null;
            }
        }

        public Node? Head;
        public Node? Tail;
        public int Length = 0;

        public CustomDoublyLinkedList(int value, bool? printCustomLinkedList = true)
        {
            Head = new Node(value);
            Tail = Head;
            Length = 1;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomDoublyLinkedList();
            }
        }

        public void Append(int value, bool? printCustomLinkedList = true)
        {
            if (Head is null || Tail is null)
            {
                throw new Exception("Head or Tail are null. Please initialize the CustomLinkedList first.");
            }

            var newNode = new Node(value);
            newNode.Previous = Tail;
            Tail.Next = newNode;
            Tail = newNode;

            Length++;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomDoublyLinkedList();
            }
        }

        public void Prepend(int value, bool? printCustomLinkedList = true)
        {
            var newNode = new Node(value);

            if (Head is null || Tail is null)
            {
                throw new Exception("Head or Tail are null. Please initialize the CustomLinkedList first.");
            }

            newNode.Next = Head;
            Head.Previous = newNode;
            Head = newNode;
            Length++;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomDoublyLinkedList();
            }
        }

        public void Insert(int index, int value, bool? printCustomLinkedList = true)
        {
            if (index < 0)
            {
                throw new Exception("index is not a valid value.");
            }

            if (Head is null || Tail is null)
            {
                throw new Exception("Head or Tail are null. Please initialize the CustomLinkedList first.");
            }

            if (index == 0)
            {
                Prepend(value);
            }
            else if (index >= Length)
            {
                Append(value);
            }
            else
            {
                var newNode = new Node(value);

                // Course solution, using TraverseToIndex method.
                var leadNode = TraverseToIndex(index - 1);
                var followerNode = leadNode?.Next;
                leadNode?.Next = newNode;
                newNode?.Previous = leadNode;
                newNode?.Next = followerNode;
                followerNode?.Previous = newNode;

                Length++;

                if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
                {
                    PrintCustomDoublyLinkedList();
                }
            }
        }

        public void Remove(int index, bool? printCustomLinkedList = true)
        {
            if (index < 0)
            {
                throw new Exception("index is not a valid value.");
            }

            if (index == 0)
            {
                Head = Head?.Next;
            }
            else
            {
                if (index >= Length) // Fallback to always remove the last one.
                {
                    index = Length - 1;
                }

                var previousNode = TraverseToIndex(index - 1);
                var nodeToRemove = previousNode?.Next;
                previousNode?.Next = nodeToRemove?.Next;
            }

            Length--;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomDoublyLinkedList();
            }
        }

        private Node? TraverseToIndex(int index)
        {
            var counter = 0;
            Node? currentNode = Head;
            while (counter < index)
            {
                currentNode = currentNode?.Next;
                counter++;
            }

            return currentNode;
        }

        private void PrintCustomDoublyLinkedList()
        {
            var array = new List<int>();
            var currentNode = Head;
            while (currentNode is not null)
            {
                array.Add(currentNode.Value);
                currentNode = currentNode.Next;
            }

            Console.Write("[ ");
            foreach (var item in array)
            {
                Console.Write($"{item} ,");
            }

            Console.Write("]");
            Console.WriteLine();
        }
    }

    // public static void PrintFullCustomDoublyLinkedList(CustomDoublyLinkedList customLinkedList)
    // {
    //     if (customLinkedList is null)
    //     {
    //         Console.WriteLine("No elements found in custom linked list.");
    //         return;
    //     }

    //     Console.WriteLine($"Head:");
    //     Console.WriteLine($"{{ value: {customLinkedList.Head!.Value},");
    //     var nextNode = customLinkedList.Head.Next;
    //     PrintNode(customLinkedList, nextNode);

    //     Console.WriteLine($"previous: {{ ");

    //     var previousNode = customLinkedList.Head.Previous;
    //     PrintNode(customLinkedList, nextNode, "Next");

    //     Console.WriteLine();
    //     Console.WriteLine($"Tail: {{ value: {customLinkedList.Tail!.Value}, next: NULL }},");
    //     Console.WriteLine($"Length: {customLinkedList.Length}");
    //     Console.WriteLine("}");
    //     Console.WriteLine();
    // }

    // private static void PrintNode(CustomDoublyLinkedList customLinkedList,
    //     CustomDoublyLinkedList.Node? currentNode)
    // {
    //     if (currentNode is null)
    //     {
    //         Console.Write("NULL } ");
    //     }
    //     else
    //     {
    //         while (currentNode is not null)
    //         {
    //             Console.Write($"{{ value: {currentNode.Value} ");
    //             Console.Write($"{{ value: {currentNode.Value} ");
    //             if (currentNode.Next != null)
    //             {
    //                 Console.Write($"{{ value: {currentNode.Value}, next: ");
    //                 PrintNode(customLinkedList, currentNode.Next);
    //             }
    //             else
    //             {
    //                 Console.Write($"{{ value: {currentNode.Value} ");
    //             }


    //         }

    //         Console.Write("NULL ");

    //         for (int i = 0; i < customLinkedList.Length; i++)
    //         {
    //             Console.Write("} ");
    //         }
    //     }

    // }

    public static void PrintFullCustomDoublyLinkedList(
    CustomDoublyLinkedList customLinkedList)
    {
        if (customLinkedList is null)
        {
            Console.WriteLine("No elements found in custom doubly linked list.");
            return;
        }

        Console.WriteLine("CustomDoublyLinkedList {");
        PrintNode("Head", customLinkedList.Head);
        PrintNode("Tail", customLinkedList.Tail);

        Console.WriteLine("  Nodes:");
        var currentNode = customLinkedList.Head;

        while (currentNode is not null)
        {
            Console.WriteLine(
                $"    {{ value: {currentNode.Value}, " +
                $"next: {FormatNodeReference(currentNode.Next)}, " +
                $"previous: {FormatNodeReference(currentNode.Previous)} }}");

            currentNode = currentNode.Next;
        }

        Console.WriteLine($"  Length: {customLinkedList.Length}");
        Console.WriteLine("}");
    }

    private static void PrintNode(
        string name,
        CustomDoublyLinkedList.Node? node)
    {
        if (node is null)
        {
            Console.WriteLine($"  {name}: null");
            return;
        }

        Console.WriteLine($"  {name}: {{ value: {node.Value},");
        Console.WriteLine($"    next: {FormatNodeReference(node.Next)},");
        Console.WriteLine($"    previous: {FormatNodeReference(node.Previous)} }}");
    }

    private static string FormatNodeReference(
        CustomDoublyLinkedList.Node? node)
    {
        return node is null ? "null" : $"{{ value: {node.Value} }}";
    }

    public static CustomDoublyLinkedList ResetCustomDoublyLinkedList()
    {
        var customLinkedList = new CustomDoublyLinkedList(10, false);
        customLinkedList.Append(5, false);
        customLinkedList.Append(16, false);
        customLinkedList.Prepend(2, false);
        return customLinkedList;
    }
}
