using System;
using Microsoft.Extensions.Logging.Abstractions;
using System.Text.Json;
using System.Security.AccessControl;
using System.Diagnostics.Tracing;

namespace CodingExercises.Trees;

public partial class Trees
{
    /*
    Binary Tree

    Imagine a Binary Tree like this:
                *
             /     \ 
            *       *  
          /  \     /  \
         *    *   *    *

    Level 0 => 2 ^ 0 = 1
    Level 1 => 2 ^ 1 = 2
    Level 2 => 2 ^ 2 = 4
    Level 3 => 2 ^ 3 = 8

    To get the # of nodes = 2 ^ h (height) - 1 => In our example binary tree => 2 ^ 3 - 1 = 7 nodes.

    log nodes = height (or steps) => log nodes = steps (to find a node).

    Then we can say this is the same:
        log 100 = 2 
        
        10 ^ 2 = 100
        
        O (log N)
          

    **Note:** This applies for balanced BT. For Unbalanced BT we will have O(n) (Worst case)
    */


    /*
    Create the following BST:
                9
             /     \ 
            4       20  
          /  \     /  \
         1    6   15    170

    var tree = new BinarySearchTree<int>();
    tree.Insert(9);
    tree.Insert(4);
    tree.Insert(6);
    tree.Insert(20);
    tree.Insert(170);
    tree.Insert(15);
    tree.Insert(1);
    tree.Print(); // from root
    */
    public class BinarySearchTree<T> where T : IComparable<T>
    {
        public class Node
        {
            public required T Value;
            public Node? Left;
            public Node? Right;
        }

        private Node? Root;

        private readonly JsonSerializerOptions jsonOptions = new()
        {
            IncludeFields = true,
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public BinarySearchTree()
        {
            Root = null;
        }

        public void Insert(T value)
        {
            var newNode = new Node { Value = value };
            if (Root is null)
            {
                Root = newNode;
                return;
            }

            // Using recursion
            //Insert(Root, newNode);

            // Naive solution, without recursion.
            var currentNode = Root;
            while (true)
            {
                int comparison = value.CompareTo(currentNode.Value);
                if (comparison < 0) // left
                {
                    if (currentNode.Left is null)
                    {
                        currentNode.Left = newNode;
                        return;
                    }

                    currentNode = currentNode.Left;
                }
                else // right
                {
                    if (currentNode.Right is null)
                    {
                        currentNode.Right = newNode;
                        return;
                    }

                    currentNode = currentNode.Right;
                }
            }
        }

        public Node? Lookup(T value)
        {
            var currentNode = Root;

            while (currentNode is not null)
            {
                var comparison = value.CompareTo(currentNode.Value);

                if (comparison == 0)
                {
                    return currentNode;
                }

                if (comparison < 0)
                {
                    currentNode = currentNode.Left;
                }
                else
                {
                    currentNode = currentNode.Right;
                }
            }

            return null;
        }

        public void Remove(T value)
        {
            if (Root is null)
            {
                Console.WriteLine("Tree is empty!");
                return;
            }

            var currentNode = Root;
            Node? parentNode = null;
            while (currentNode is not null)
            {
                var comparison = value.CompareTo(currentNode.Value);
                if (comparison < 0)
                {
                    parentNode = currentNode;
                    currentNode = currentNode.Left;
                }
                else if (comparison > 0)
                {
                    parentNode = currentNode;
                    currentNode = currentNode.Right;
                }
                else if (comparison == 0)
                {
                    // We have a match, get to tork!

                    // Option 1: No right child
                    if (currentNode.Right is null)
                    {
                        if (parentNode is null)
                        {
                            Root = currentNode.Left;
                        }
                        else
                        {
                            // If parent > current value, make current left child a child of parent
                            var childComparison = currentNode.Value.CompareTo(parentNode.Value);
                            if (childComparison < 0)
                            {
                                parentNode.Left = currentNode.Left;
                            }

                            // If parent < current value, make left child a right child of parent
                            else if (childComparison > 0)
                            {
                                parentNode.Right = currentNode.Right;
                            }
                        }
                    }

                    // Option 2: Right child which doesn't have a left child
                    else if (currentNode.Right.Left is null)
                    {
                        if (parentNode is null)
                        {
                            Root = currentNode.Left;
                        }
                        else
                        {
                            currentNode.Right.Left = currentNode.Left;

                            // If parent > current value, make right child of the left the parent
                            var childComparison = currentNode.Value.CompareTo(parentNode.Value);
                            if (childComparison < 0)
                            {
                                parentNode.Left = currentNode.Right;
                            }

                            // If parent < current value, make right child a right child of the parent
                            else if (childComparison > 0)
                            {
                                parentNode.Right = currentNode.Right;
                            }
                        }
                    }

                    // Option 3: Right child that has a left child
                    else
                    {
                        // Find the Right child's left most child
                        var leftMost = currentNode.Right.Left;
                        var leftMostParent = currentNode.Right;
                        while (leftMost.Left is not null)
                        {
                            leftMostParent = leftMost;
                            leftMost = leftMost.Left;
                        }

                        // Parent's left subtree is now leftmost's right subtree
                        leftMostParent.Left = leftMost.Right;
                        leftMost.Left = currentNode.Left;
                        leftMost.Right = currentNode.Right;

                        if (parentNode is null)
                        {
                            Root = leftMost;
                        }
                        else
                        {
                            var childComparison = currentNode.Value.CompareTo(parentNode.Value);
                            if (childComparison < 0)
                            {
                                parentNode.Left = leftMost;
                            }
                            else if (childComparison > 0)
                            {
                                parentNode.Right = leftMost;
                            }
                        }
                    }

                    Console.WriteLine($"Node with value {value} was found and removed!");
                    return;
                }
            }

            Console.WriteLine($"Node with value {value} was not found!");
        }

        public Node? Traverse() => Traverse(Root);

        public void PrintTreeJson()
        {
            Console.WriteLine(JsonSerializer.Serialize(Traverse(), jsonOptions));
        }

        public void PrintNodeJson(Node? node)
        {
            Console.WriteLine(JsonSerializer.Serialize(Traverse(node), jsonOptions));
        }

        // Print using a "plain" canvas (chars)
        public void PrintCanvas()
        {
            if (Root is null)
            {
                Console.WriteLine("(empty)");
                return;
            }

            var height = GetHeight(Root);
            var labelWidth = GetMaxLabelWidth(Root);
            var width = (1 << height) * (labelWidth + 1);
            var canvas = new char[height * 2 - 1][];

            for (var row = 0; row < canvas.Length; row++)
            {
                canvas[row] = new char[width];
                Array.Fill(canvas[row], ' ');
            }

            Draw(Root, depth: 0, index: 0, width, canvas);

            foreach (var row in canvas)
                Console.WriteLine(new string(row).TrimEnd());
        }

        private static void Insert(Node currentNode, Node newNode)
        {
            var comparison = newNode.Value.CompareTo(currentNode.Value);

            if (comparison == 0)
            {
                return; // This BST ignores duplicates.
            }

            if (comparison < 0)
            {
                if (currentNode.Left is null)
                {
                    currentNode.Left = newNode;
                }
                else
                {
                    Insert(currentNode.Left, newNode);
                }

                return;
            }

            if (currentNode.Right is null)
            {
                currentNode.Right = newNode;
            }
            else
            {
                Insert(currentNode.Right, newNode);
            }
        }

        private static Node? Traverse(Node? node)
        {
            if (node is null)
            {
                return null;
            }

            return new Node
            {
                Value = node.Value,
                Left = Traverse(node.Left),
                Right = Traverse(node.Right)
            };
        }

        private static int GetHeight(Node? node) =>
            node is null ? 0 : 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));

        private static int GetMaxLabelWidth(Node? node)
        {
            if (node is null)
            {
                return 0;
            }

            var labelWidth = (Convert.ToString(node.Value) ?? "").Length;
            return Math.Max(labelWidth,
                Math.Max(GetMaxLabelWidth(node.Left), GetMaxLabelWidth(node.Right)));
        }

        private static void Draw(Node? node, int depth, long index, int width, char[][] canvas)
        {
            if (node is null)
            {
                return;
            }

            var center = GetCenter(width, depth, index);
            var label = Convert.ToString(node.Value) ?? "";
            var start = center - label.Length / 2;

            for (var i = 0; i < label.Length; i++)
            {
                canvas[depth * 2][start + i] = label[i];
            }

            if (node.Left is not null)
            {
                var childCenter = GetCenter(width, depth + 1, index * 2);
                canvas[depth * 2 + 1][(center + childCenter) / 2] = '/';
                Draw(node.Left, depth + 1, index * 2, width, canvas);
            }

            if (node.Right is not null)
            {
                var childCenter = GetCenter(width, depth + 1, index * 2 + 1);
                canvas[depth * 2 + 1][(center + childCenter) / 2] = '\\';
                Draw(node.Right, depth + 1, index * 2 + 1, width, canvas);
            }
        }

        private static int GetCenter(int width, int depth, long index) =>
            (int)(((2 * index + 1) * width) / (1L << (depth + 1)));

    }
}
