namespace DataStructureLibrary.Graph;

public class Vertex<T>
{
    public uint Id;
    public string Name;
    public T Data;
    public Vertex(uint id, string name, T data)
    {
        Id = id;
        Name = name;
        Data = data;
    }
}
