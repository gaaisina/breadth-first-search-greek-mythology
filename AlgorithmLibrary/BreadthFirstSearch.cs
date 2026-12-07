using DataStructureLibrary.Graph;
namespace AlgorithmLibrary.BreadthFirstSearch;

public class BreadthFirstSearch<T> 
{
    BreadthFirstSearch() { }

    public static List<Vertex<T>> BFSearch(Vertex<T> start, Graph<T> graph) {
        
        // list where we will save all the visited vertices
        List<Vertex<T>> visited = new List<Vertex<T>>();

        // queue to store the vertices to be visited
        Queue<Vertex<T>> queue = new Queue<Vertex<T>>();

        // add the starting node to the queue
        queue.Enqueue(start);



        while (queue.Count > 0)
        {
            // remove the vertex from the 
            Vertex<T> vertex = queue.Dequeue();

            if (!visited.Contains(vertex))
            {
                visited.Add(vertex);

                List<Vertex<T>> neighbours = graph.GetNeighbouringVertices(vertex);

                foreach(Vertex<T> neighbour in neighbours)
                {
                    queue.Enqueue(neighbour);
                }

        
            }
        }

        return visited;
    }
}
