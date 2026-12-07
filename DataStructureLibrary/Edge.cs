namespace DataStructureLibrary.Graph;

public class Edge<T>
{
    public uint Id;
    public Vertex<T> Source;
    public Vertex<T> Target;

    // Constructors
    public Edge(uint id, Vertex<T> source, Vertex<T> target)
    {
        Id = id;
        Source = source;
        Target = target;
    }
}