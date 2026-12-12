using System.Linq.Expressions;
using System.Net.Http.Headers;

namespace DataStructureLibrary.Graph;

public class Graph<T>
{
    private LinkedList<Vertex<T>> _vertices;
    private LinkedList<Edge<T>> _edges;

    public Graph()
    {
        _vertices = new LinkedList<Vertex<T>>();
        _edges = new LinkedList<Edge<T>>();
    }

    // Adding a vertex
    public Vertex<T> AddVertex(string name, T data)
    {
        Vertex<T>? v = HasVertex(name);

        if(v == null)
        {
            Vertex<T> newV = new Vertex<T>((uint)_vertices.Count, name, data);
            _vertices.AddLast(newV);

            return newV;
        }

        return v;
    }

    // method overloading
    public Vertex<T>? HasVertex(string name)
    {
        foreach(Vertex<T> v in _vertices)
        {
            if(v.Name == name)
            {
                return v;
            }
        }
        return null;
    }

    // method that gets the neighbours of a vertices
    public List<Vertex<T>> GetNeighbouringVertices(Vertex<T> v)
    {
        // create an empty list where we will save edges
        List<Vertex<T>> neighbours= new List<Vertex<T>>();

        foreach(Edge<T> e in _edges)
        {
            if(e.Source == v)
            {
                neighbours.Add(e.Target);
            }
            else if(e.Target == v)
            {
                neighbours.Add(e.Source);
            }
        };

        return neighbours;
    }

    // edges
    public Edge<T>? AddEdge(Vertex<T>? source, Vertex<T>? target)
    {
        if(source == null || target == null) return null;

        // Check if the edge already exists
        Edge<T>? e = HasEdge(source, target);

        if(e == null)
        {
            Edge<T> newE = new Edge<T>((uint)_edges.Count, source, target);
            _edges.AddLast(newE);
            return newE;
        }

        return e;
    }

    public Edge<T>? HasEdge(Vertex<T>? source, Vertex<T>? target)
    {
        // Case 1: Either the source or target vertex is null
        if (source == null || target == null) return null;

        // Case 2: Both vertices exist, check if an edge exists between them
        foreach(Edge<T> e in _edges)
        {
            if(e.Source == source && e.Target == target)
                return e;
        }

        return null;
    }

    // graph
    public void PrintGraph()
    {
        Console.WriteLine("The total number of vertices is " + _vertices.Count);
        Console.WriteLine("The total number of edges is " + _edges.Count);
        Console.WriteLine("==============================");

         foreach (Vertex<T> v in _vertices)
        {
            Console.WriteLine($"V({v.Id}) = {v.Name}");
        }
        Console.WriteLine("==============================");

        // Edge list
        foreach (Edge<T> e in _edges)
        {
            Console.WriteLine($"E({e.Id}) = V({e.Source.Name}) -- V({e.Target.Name})");
        }
        Console.WriteLine("==============================");
    }

}