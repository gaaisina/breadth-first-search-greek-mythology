namespace BFSImplementation;

using System.Diagnostics;
using AlgorithmLibrary;
using AlgorithmLibrary.BreadthFirstSearch;
using DataStructureLibrary.Graph;class Program
{
    static void Main()
    {
        Console.WriteLine("BFS porject");
        Graph<string> graph = new Graph<string>();
        Vertex<string> v1 = graph.AddVertex("Gaia", "top");
        Vertex<string> v2 = graph.AddVertex("Chaos", "chaos");
        Vertex<string> v3 = graph.AddVertex("Uranus", "uranus");
        Vertex<string> v4 = graph.AddVertex("Cronus", "cronus");
        // edges
        graph.AddEdge(v1, v2);
        graph.AddEdge(v1, v3);
        graph.AddEdge(v1, v4);
        graph.PrintGraph();

    }
}
