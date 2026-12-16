using System;

namespace CodingExercises.LinkedLists;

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

