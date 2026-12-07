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
        Vertex<string> gaia = graph.AddVertex("Gaia", "top");
        Vertex<string> chaos = graph.AddVertex("Chaos", "chaos");
        Vertex<string> uranus = graph.AddVertex("Uranus", "uranus");
        Vertex<string> cronus = graph.AddVertex("Cronus", "cronus");
        Vertex<string> rhea = graph.AddVertex("Rhea", "top");
        Vertex<string> zeus = graph.AddVertex("Zeus", "top");
        Vertex<string> athena = graph.AddVertex("Athena", "top");
        Vertex<string> hera = graph.AddVertex("Hera", "top");
        // edges
        graph.AddEdge(chaos, gaia);
        graph.AddEdge(gaia, uranus);
        graph.AddEdge(gaia, cronus);
        graph.AddEdge(uranus, cronus);
        graph.AddEdge(cronus, rhea);
        graph.AddEdge(cronus, zeus);
        graph.AddEdge(rhea, zeus);
        graph.AddEdge(zeus, hera);
        graph.AddEdge(zeus, athena);
        //graph.PrintGraph();

        List<Vertex<string>> result = BreadthFirstSearch<string>.BFSearch(chaos, graph);


        foreach(Vertex<string> way in result)
        {
            Console.WriteLine(way.Name);
        };
    }
}
