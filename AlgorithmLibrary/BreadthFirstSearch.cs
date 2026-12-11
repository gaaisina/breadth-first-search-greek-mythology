using System.Data;
using System.Net;
using DataStructureLibrary.Graph;
namespace AlgorithmLibrary.BreadthFirstSearch;

public class BreadthFirstSearch<T> 
{
    BreadthFirstSearch() { }

    public static List<Vertex<T>> bfSearch(Vertex<T> start, Graph<T> graph) {
        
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
                    if (!visited.Contains(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                    
                }
        
            }
        }

        return visited;
    }

    public static List<Vertex<T>> relationSearch(Vertex<T> start, Vertex<T> end, Graph<T> graph)
    {
        List<Vertex<T>> visited = new List<Vertex<T>>();

        Queue<List<Vertex<T>>> queue = new Queue<List<Vertex<T>>>();

        List<Vertex<T>> startRoute = new List<Vertex<T>>();
        // the starting route, only including the start node
        startRoute.Add(start);
        queue.Enqueue(startRoute);
        while (queue.Count > 0)
        {
            List<Vertex<T>> route = queue.Dequeue();
            
            Vertex<T> currentGod = route[route.Count - 1];

            if (currentGod == end)
            {
                return route;
            }

            if (!visited.Contains(currentGod))
            {
                visited.Add(currentGod);
                List<Vertex<T>> neighbours = graph.GetNeighbouringVertices(currentGod);

                foreach(Vertex<T> neighbour in neighbours)
                {
                    List<Vertex<T>> newPath = new List<Vertex<T>>(route);
                    newPath.Add(neighbour);
                    queue.Enqueue(newPath);
                }
            }
        }
        return visited;
    
    }
}
