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
        public class Node
        {
            public int Value { get; }
            public Node? Next { get; internal set; }

            public Node(int value)
            {
                Value = value;
                Next = null;
            }
        }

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
                PrintCustomSinglyLinkedList();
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


            // Better solution.
            Tail.Next = newNode;
            Tail = newNode;

            /*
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

            Length++;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomSinglyLinkedList();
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
                PrintCustomSinglyLinkedList();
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
                var leadNode = TraverseToIndex(index - 1);
                var followerNode = leadNode?.Next;
                leadNode?.Next = newNode;
                newNode.Next = followerNode;

                Length++;

                if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
                {
                    PrintCustomSinglyLinkedList();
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
                PrintCustomSinglyLinkedList();
            }
        }

        public void Reverse(bool? printCustomLinkedList = true)
        {
            /*
            Reverses the list in place.

            - previousNode is the already-reversed part; it starts as null.
            - currentNode is the node currently being processed.
            - nextNode saves the rest of the original list before currentNode.Next is changed.

            Each iteration redirects currentNode.Next to previousNode, then advances both
            references using the saved nextNode. We still traverse the original list forward,
            while reversing the direction of its links.

            The original Head becomes the new Tail. When the loop ends, previousNode points
            to the new Head.

            Dry Run:
            Input:              1 --> 10 --> 5 --> 16
            Expected Output:    16 -> 5 -> 10 -> 1
            -------------------

            previousNode = null
            currentNode = 1->10

            1 =>	nextNode	currentNode		    previousNode
                    10->5		1->null => 10->5	1->null

            2 =>	nextNode	currentNode		    previousNode
                    5->16		10->1 => 5-16		10->1		

            2 =>	nextNode	currentNode		    previousNode
                    16->null	5->10 => 16-null	5->10

            2 =>	nextNode	currentNode		    previousNode
                    null		16->5 => null		16->5

            Head = 16-> 5 -> and so on.
            */
            Node? previousNode = null;
            var currentNode = Head;

            Tail = Head; // We know the last element will be the first

            while (currentNode is not null)
            {
                var nextNode = currentNode.Next; // Keep the rest of the list
                currentNode.Next = previousNode; // Reverse the pointer

                previousNode = currentNode;       // Move previousNode ahead
                currentNode = nextNode;           // Move currentNode ahead
            }

            Head = previousNode;

            if (printCustomLinkedList.HasValue && printCustomLinkedList.Value)
            {
                PrintCustomSinglyLinkedList();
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

        private void PrintCustomSinglyLinkedList()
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

    public static void PrintFullCustomSinglyLinkedList(CustomSinglyLinkedList customLinkedList)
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

    public static CustomSinglyLinkedList ResetCustomSinglyLinkedList()
    {
        var customLinkedList = new CustomSinglyLinkedList(10, false);
        customLinkedList.Append(5, false);
        customLinkedList.Append(16, false);
        customLinkedList.Prepend(1, false);
        return customLinkedList;
    }
}
