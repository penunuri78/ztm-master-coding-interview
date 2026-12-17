using System;

namespace CodingExercises.StacksAndQueues;

public partial class StacksAndQueues
{
    #region [ QUEUE WITH LINKED LISTS ]
    public class QueueWithLinkedList
    {
        /*
        A Queue is better to be implemented using Linked Lists.
        * Arrays uses indices. If we remove the first element, we need to shift the rest of the array (O (n)).
            0       1       2           0       1       
            --      --      --          --      --     
            Item1   Item2   Item3 =>    Item2   Item3
        
        * With Linked Lists, we have pointers. If we need to remove the first element, 
          we just update the Head and the Tail pointers reference (O (1)).
            Head            Tail                Head    Tail
            --      --      --          --      --      --
            Item1   Item2   Item3 =>    Item1   Item2   Item3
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

        private Node? First;
        private Node? Last;
        private int Length;

        public QueueWithLinkedList()
        {
            First = null;
            Last = null;
            Length = 0;
        }

        public void Enqueue(int value)
        {
            Console.WriteLine();
            Console.Write("Enqueue: ");

            var newNode = new Node(value);

            Console.WriteLine($"Pushed value: {newNode.Value}.");
            if (Length == 0)
            {
                First = newNode;
                Last = newNode;
                Peek();
            }
            else
            {
                // My naive solution
                // var lastItem = First;
                // while (lastItem.Next is not null)
                // {
                //     lastItem = lastItem.Next;
                // }

                // lastItem.Next = newNode;

                Last?.Next = newNode;
                Last = newNode; // When we do this, since First = Last, they share the same reference for "Node",
                                // hence we are also updating the reference of the Node.
                                // Therefore, First.Next is updated too. (is like First.Next ? Last.Next).
                Peek();
            }

            Length++;
        }

        public void Dequeue()
        {
            Console.WriteLine();
            Console.Write("Pop: ");

            if (Length <= 0)
            {
                Console.WriteLine("Can't Dequeue on empty Queue.");
                return;
            }

            Console.WriteLine($"Popped value: {First?.Value}.");
            if (Length == 1)
            {
                Last = First = null;
            }
            else
            {
                First = First?.Next;
            }

            Length--;
            Peek();
        }

        public void Peek()
        {
            Console.WriteLine($"Peek: {(First is not null ? First.Value : "null")}");
        }
    }
    #endregion

    #region [ QUEUE WITH STACKS ]
    public class QueueWithStack
    {

        private Stack<int> inputStack;
        private Stack<int> outputStack;

        public QueueWithStack()
        {
            inputStack = new Stack<int>();
            outputStack = new Stack<int>();
        }

        public void Push(int x)
        {
            // Move elements from outputStack to inputStack
            while (outputStack.Count > 0)
            {
                inputStack.Push(outputStack.Pop());
            }

            // Push the new element onto inputStack
            inputStack.Push(x);

            // Move elements from inputStack to outputStack
            while (inputStack.Count > 0)
            {
                outputStack.Push(inputStack.Pop());
            }

            Peek();
        }

        public void Pop()
        {
            if (outputStack.Count == 0)
            {
                Console.WriteLine($"Queue is empty!!!");
                return;
            }

            Console.WriteLine($"Pop: {outputStack.Pop()} ");

            Peek();
        }

        public void Peek()
        {
            if (outputStack.Count == 0)
            {
                Console.WriteLine($"Queue is empty!!!");
                return;
            }

            Console.WriteLine($"Peek: {outputStack.Peek()} ");
        }

        public bool Empty()
        {
            return outputStack.Count == 0;
        }
    }
    #endregion
}
