using System;
using System.ComponentModel;

namespace CodingExercises.LinkedLists;

public partial class LinkedLists
{
    /*
    A Linked List can be depicted as:
    linked list: apples --> grapes --> pears
    appes
    8947  --> grapes
              8742   --> pears
                         372   --> null

    prepend => O(1)   
    append => O(1)
    lookup => O(n)
    insert => O(n)
    delete => O(n)
    */

    /*
    Custom Linked List as:
    10 --> 5 --> 16 --> 32
    */

    public class CustomSinglyLinkedList
    {
        public Node? Head;
        public Node? Tail;
        public int Length = 0;

        public CustomSinglyLinkedList(int value, bool? printCustomLinkedList = true)
        {
            Head = new Node(value);
            Tail = Head;
            Length = 1;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomLinkedList();
            }
        }

        public void Append(int value, bool? printCustomLinkedList = true)
        {
            if (Head is null || Tail is null)
            {
                throw new Exception("Head or Tail are null. Please initialize the CustomLinkedList first.");
            }

            var newNode = new Node(value);

            // My naive solution. Loop until we get the proper "next".
            // Tail = newNode;

            // if (Head.Next is null)
            // {
            //     Head.Next = newNode;
            // }
            // else
            // {
            //     var lastNode = Head;
            //     while (lastNode.Next is not null)
            //     {
            //         lastNode = lastNode.Next;
            //     }

            //     lastNode.Next = newNode;
            // }


            /*
            Better solution.
            1. The constructor creates:
                Head = Node(n)
                Tail = Head
            
            2. Therefore, Head and Tail refer to the same Node object:
                Head -\
                       => Node(n)
                Tail -/
            
            3. When Append(m) executes:
                var newNode = new Node(m);
                Tail.Next = newNode;
                Tail = newNode;

                a) `Tail.Next = newNode` updates the existing last node's `Next` reference.
                b) Because `Tail` initially references the same Node object as `Head`, this also changes `Head.Next`.
                c) `Tail = newNode` then changes the `Tail` property to point to the new node.

            4. The result is:
                Head -> Node(10) -> Node(5) <- Tail

                So `Head.Next` does not change because of `Tail = newNode`. It changes earlier at `Tail.Next = newNode`.
            */

            Tail.Next = newNode;
            Tail = newNode;
            Length++;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomLinkedList();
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
            Head = newNode;
            Length++;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomLinkedList();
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

                // My solution.
                // Node? currentNode = Head;
                // for (int i = 1; i <= index; i++)
                // {
                //     if (i == index)
                //     {
                //         newNode.Next = currentNode?.Next;
                //         currentNode?.Next = newNode;
                //     }

                //     currentNode = currentNode?.Next;
                // }

                // Course solution, using TraverseToIndex method.
                var previousNode = TraverseToIndex(index - 1);
                var holdingPointer = previousNode?.Next;
                previousNode?.Next = newNode;
                newNode.Next = holdingPointer;

                Length++;

                if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
                {
                    PrintCustomLinkedList();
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
                PrintCustomLinkedList();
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

        private void PrintCustomLinkedList()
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

    public static void PrintFullCustomLinkedList(CustomSinglyLinkedList customLinkedList)
    {
        if (customLinkedList is null)
        {
            Console.WriteLine("No elements found in custom linked list.");
            return;
        }

        Console.WriteLine("{");
        Console.Write($"Head: {{ value: {customLinkedList.Head!.Value}, next: ");

        var currentNode = customLinkedList.Head.Next;
        if (currentNode is null)
        {
            Console.Write("NULL } ");
        }
        else
        {
            while (currentNode is not null)
            {
                Console.Write($"{{ value: {currentNode.Value}, next: ");
                currentNode = currentNode.Next;
            }

            Console.Write("NULL ");

            for (int i = 0; i < customLinkedList.Length; i++)
            {
                Console.Write("} ");
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Tail: {{ value: {customLinkedList.Tail!.Value}, next: NULL }},");
        Console.WriteLine($"Length: {customLinkedList.Length}");
        Console.WriteLine("}");
        Console.WriteLine();
    }

    public static CustomSinglyLinkedList ResetCustomLinkedList()
    {
        var customLinkedList = new CustomSinglyLinkedList(10, false);
        customLinkedList.Append(5, false);
        customLinkedList.Append(16, false);
        customLinkedList.Prepend(2, false);
        return customLinkedList;
    }
}
