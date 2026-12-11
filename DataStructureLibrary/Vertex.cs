namespace DataStructureLibrary.Graph;

public class Vertex<T>
{
    public uint Id;
    public string Name;
    public T Role;
    public Vertex(uint id, string name, T role)
    {
        Id = id;
        Name = name;
        Role = role;
    }
}
