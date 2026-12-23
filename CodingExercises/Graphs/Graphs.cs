using System;

namespace CodingExercises.Graphs;

public partial class Graphs
{
    /*
    For an undirected unweighted cyclic graph:
         2 <------------> 0
        / \
       /   \
    1 <----> 3

    we can represent a graph in 3 different ways:

    1) Edge List:
        Each pair represents how each element is connected.
        - 0 is corrected to 2 (both ways)
        - 2 is connected to 3
        - 2 is connected to 1
        - 1 is connected to 3

        var graph = [ [0,2], [2,3], [2,1], [1,3] ]

    2) Adjacent List:
        Each index, that is the value of the node, represents the connection.
        - At index 0, the node 0 is connected to 2.
        - At index 1, the node 1 is connected to 2 and 3
        - At index 2, the node 2 is connected to 0, 1 and 3
        - At index 3, the node 3 is connected to 1 and 2
    
        var graph = [ [2], [2,3], [0,1,3], [1,2]];

    3) Adjacent Matrix
        A Matrix of 0 and 1, representing whether a node x (at index n) 
        has a connection with node y (at index n). 0 means no, 1 means yes.
        
        var graph = {
            0: [0, 0, 1, 0], --> Node 0 has a connection with the node at index 2, which is Node 2.
            1: [0, 0, 1, 1], --> Node 1 have connections with nodes at index 2 and 3, which are Nodes 2 and 3.
            2: [1, 1, 0, 1], --> Node 2 have connections with nodes at index 0, 1 and 3, which are Nodes 0, 1 and 3.
            3: [0, 1, 1, 0]  --> Node 3 have connections with nodes at index 1 and 2, which are Nodes 1 and 2.
        };
    */


    /*
    Graph:
      3 ------- 4 ------- 5
      |         |         |
      |         |         |
      1 ------- 2         6
       \       /
        \     /
           0
    */

    public class Graph<T> where T : notnull
    {
        private readonly Dictionary<T, List<T>> AdjacentList;
        private int NumberOfNodes;

        public Graph()
        {
            NumberOfNodes = 0;
            AdjacentList = [];
        }

        public void AddVertex(T node)
        {
            AdjacentList.TryAdd(node, []);
            NumberOfNodes++;
        }

        public void AddEdge(T node1, T node2)
        {

            // Of course we need to add logic to prevent duplicated nodes, etc.
            if (!AdjacentList.TryGetValue(node1, out List<T>? node1Edges))
            {
                Console.WriteLine($"Node {node1} does not exist.");
                return;
            }

            node1Edges ??= [];
            node1Edges.Add(node2);

            // undirected graph
            if (!AdjacentList.TryGetValue(node2, out List<T>? node2Edges))
            {
                Console.WriteLine($"Node {node2} does not exist.");
                return;
            }

            node2Edges ??= [];
            node2Edges.Add(node1);
        }

        public void ShowConnections()
        {
            var allNodes = AdjacentList.Keys;
            foreach (var node in allNodes)
            {
                var nodeConnections = AdjacentList[node];
                var connections = string.Empty;
                foreach (var vertex in nodeConnections)
                {
                    connections += vertex + " | ";
                }

                Console.WriteLine($"{node} --> {connections}");
            }

        }
    }
}
