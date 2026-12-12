namespace BFSImplementation;

using System.Diagnostics;
using AlgorithmLibrary;
using AlgorithmLibrary.BreadthFirstSearch;
using DataStructureLibrary.Graph;
class Program
{
    static void Main()
    {
        Console.WriteLine("Graph: ");
        Graph<string> graph = new Graph<string>();
        Vertex<string> kronos = graph.AddVertex("Kronos", "king of the Titans");
        Vertex<string> rhea = graph.AddVertex("Rhea", "mother of the gods");
        Vertex<string> zeus = graph.AddVertex("Zeus", "king of the gods");
        Vertex<string> hera = graph.AddVertex("Hera", "queen of hte gods");
        Vertex<string> poseidon = graph.AddVertex("Poseidon", "god of the sea");
        Vertex<string> demeter = graph.AddVertex("Demeter", "goddess of harvest");
        Vertex<string> hestia = graph.AddVertex("Hestia", "goddess of the hearth");
        Vertex<string> hades = graph.AddVertex("Hades", "god of the underworld");
        Vertex<string> athena = graph.AddVertex("Athena", "goddess of wisdom");
        Vertex<string> apollo = graph.AddVertex("Apollo", "god of the sun and music");
        Vertex<string> artemis = graph.AddVertex("Artemis", "goddess of the hunt");
        Vertex<string> ares = graph.AddVertex("Ares", "god of war");
        Vertex<string> aphrodite = graph.AddVertex("Aphrodite", "goddess of love");
        Vertex<string> hephaestus = graph.AddVertex("Hephaestus", "god of the forge");
        Vertex<string> hermes = graph.AddVertex("Hermes", "messenger of the gods");
        Vertex<string> dionysus = graph.AddVertex("Dionysus", "god of wine");
        // edges
        graph.AddEdge(kronos, rhea);
        graph.AddEdge(kronos, zeus);
        graph.AddEdge(kronos, hera);
        graph.AddEdge(kronos, poseidon);
        graph.AddEdge(kronos, demeter);
        graph.AddEdge(kronos, hestia);
        graph.AddEdge(kronos, hades);
        graph.AddEdge(rhea, zeus);
        graph.AddEdge(rhea, hera);
        graph.AddEdge(rhea, poseidon);
        graph.AddEdge(rhea, demeter);
        graph.AddEdge(rhea, hestia);
        graph.AddEdge(rhea, hades);
        graph.AddEdge(zeus, hera);
        graph.AddEdge(zeus, athena);
        graph.AddEdge(zeus, apollo);
        graph.AddEdge(zeus, artemis);
        graph.AddEdge(zeus, hermes);
        graph.AddEdge(zeus, dionysus);
        graph.AddEdge(zeus, ares);
        graph.AddEdge(hera, ares);
        graph.AddEdge(hera, hephaestus);
        graph.AddEdge(apollo,artemis);
        graph.AddEdge(aphrodite, hephaestus);
        graph.AddEdge(aphrodite, ares);

        // prints out the graph information
        graph.PrintGraph();

        // BFS algorithm, prints out all reachable vertices with steps between them
        Console.WriteLine($"All vertices reached by BFS from {apollo.Name}");
        PrintBFSeachSteps(apollo, graph);
        

        // finds the shortest path, prints out the steps
        List<Vertex<string>> path = BreadthFirstSearch<string>.FindPath(apollo, hades, graph);

        Console.WriteLine("==============================");
        Console.WriteLine($"How {apollo.Name} and {hades.Name} connected:");

        if(path.Count == 0)
        {
            Console.WriteLine("No connection found.");
        }
        else
        {
            foreach(Vertex<string> vertex in path)
            {
                Console.Write(vertex.Name + " -> ");
            }
        }
        
    }

    static void PrintBFSeachSteps(Vertex<string> start, Graph<string> graph)
    {
        List<Vertex<string>> result = BreadthFirstSearch<string>.BFSearch(start, graph);

        foreach (Vertex<string> currentVertex in result) {

            List<Vertex<string>> path = BreadthFirstSearch<string>.FindPath(start, currentVertex, graph);

            int steps = path.Count - 1;

            Console.WriteLine($"{currentVertex.Name} ({currentVertex.Data}) - {steps} steps");
        }
    }
}
