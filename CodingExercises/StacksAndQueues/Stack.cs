using System;

namespace CodingExercises.StacksAndQueues;

public partial class StacksAndQueues
{
    /*
        Stacks can be implemented both using Arrays and Linked Lists.
        In Javascript, it's better to use Array because they are already resized dynamically.
        In C#, we'd use List<T>.
    */

    #region [ STACK WITH LINKED LISTS ]
    public class StackWithLinkedList
    {
        /*
        Using Linked Lists:
        */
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

        private Node? Top;
        private Node? Bottom;
        private int Length;

        public StackWithLinkedList()
        {
            Top = null;
            Bottom = null;
            Length = 0;
        }

        public void Push(int value)
        {
            Console.WriteLine();
            Console.Write("Push: ");

            var newNode = new Node(value);

            if (Length == 0)
            {
                Top = newNode;
                Bottom = newNode;
                Console.WriteLine($"Pushed value: {Top?.Value}.");
                Peek();
            }
            else
            {
                // My naive solution: Traverse
                //Console.WriteLine($"Pushed value: {newNode?.Value}.");
                //Top = newNode;                
                // var currentNode = Bottom;
                // var counter = 1;
                // while (counter < Length)
                // {
                //     currentNode = currentNode?.Next;
                //     counter++;
                // }

                // currentNode?.Next = Top;

                // A better solution: Just assign the Top current pointer, and switch it. O(1).
                Console.WriteLine($"Pushed value: {newNode?.Value}.");
                var holdingPointer = Top;
                Top = newNode;
                Top?.Next = holdingPointer;

                Peek();
            }

            Length++;
        }

        public void Pop()
        {
            Console.WriteLine();
            Console.Write("Pop: ");

            if (Length <= 0)
            {
                Console.WriteLine("Can't Pop on empty Stack.");
                return;
            }

            if (Length == 1)
            {
                Console.WriteLine($"Popped value: {Top?.Value}.");
                Bottom = Top = null;
            }
            else
            {

                // My naive solution: Traverse (O (n))
                // var currentNode = Bottom;
                // var lastNode = currentNode;
                // var counter = 0;
                // while (counter < Length)
                // {
                //     if (currentNode?.Next is not null)
                //     {
                //         lastNode = currentNode;
                //     }

                //     currentNode = currentNode?.Next;
                //     counter++;
                // }


                // Console.WriteLine($"Popped value: {lastNode?.Next?.Value}.");
                // lastNode?.Next = null;
                // Top = lastNode;

                // **********************************************
                // A better solution: (O (1)) 
                // With the approach followed on Push, now Bottom has no relation to Top.
                // All the elements are linked in Top. So we just decreased Top.
                Console.WriteLine($"Popped value: {Top?.Value}.");
                Top = Top?.Next;
            }

            Length--;
            Peek();
        }

        public void Peek()
        {
            Console.WriteLine($"Top Value (Peek): {(Top is not null ? Top.Value : "null")}");
        }
    }
    #endregion

    #region [ STACK WITH ARRAYS ]
    public class StackWithArrays
    {
        private int[] Stack; // We can use List<int>, but wanted to get fancy and mimic Javascript, using Array.Resize
        private int Length;

        public StackWithArrays()
        {
            Stack = [];
            Length = 0;
        }

        public void Push(int value)
        {
            Console.WriteLine();
            Console.Write("Push: ");

            Array.Resize(ref Stack, Length + 1);
            Stack[Length] = value;
            Console.WriteLine($"Pushed value: {value}.");
            Length++;
            Peek();
        }

        public void Pop()
        {
            Console.WriteLine();
            Console.Write("Pop: ");

            if (Length == 0)
            {
                Console.WriteLine("Can't Pop on empty Stack.");
                return;
            }

            Console.WriteLine($"Popped value: {Stack[Length - 1]}");
            Array.Resize(ref Stack, Length - 1);
            Length--;
            Peek();
        }

        public void Peek()
        {
            Console.WriteLine($"Peek: {(Length > 0 ? Stack[Length - 1] : "null")}");
        }
    }
    #endregion
}
