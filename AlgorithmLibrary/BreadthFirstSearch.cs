using System.Data;
using System.Net;
using DataStructureLibrary.Graph;
namespace AlgorithmLibrary.BreadthFirstSearch;

public class BreadthFirstSearch<T> 
{
    BreadthFirstSearch() { }
    // returns everyone who is conneceted to a god
    // basically all the vertices BFS could reach
    // closest are forst because direct connections are processed first
    public static List<Vertex<T>> BFSearch(Vertex<T> start, Graph<T> graph) {
        
        // list where we will save all the visited vertices
        List<Vertex<T>> visited = new List<Vertex<T>>();

        // queue to store the vertices to be visited
        Queue<Vertex<T>> queue = new Queue<Vertex<T>>();


        // add the starting node to the queue
        queue.Enqueue(start);

        // while the queue isn't empty
        while (queue.Count > 0)
        {
            // remove the vertex from the queue
            Vertex<T> vertex = queue.Dequeue();

            //if the vertex is already visited - dequeue
            if (!visited.Contains(vertex))
            {   
                // mark the vertex as visited
                visited.Add(vertex);

                // ask the graph for the neighbours of the vertex
                List<Vertex<T>> neighbours = graph.GetNeighbouringVertices(vertex);

                // go through all the neighbours and put the not visited once to the queue
                foreach(Vertex<T> neighbour in neighbours)
                {
                    if (!visited.Contains(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                    
                }
        
            }
        }
        // when the queue is empty return the visited gods
        return visited;
    }

    // lets us see the shortest path form one vertex to another
    // essentialy - tracing back they way
    // similar logic to BFSearch
    public static List<Vertex<T>> FindPath(Vertex<T> start, Vertex<T> end, Graph<T> graph)
    {   
        List<Vertex<T>> visited = new List<Vertex<T>>();

        // holds lists of gods
        Queue<List<Vertex<T>>> queue = new Queue<List<Vertex<T>>>();

        // create a path that contains only the strring vertex
        List<Vertex<T>> startRoute = new List<Vertex<T>>();
        startRoute.Add(start);

        // put the string oath in the queue
        queue.Enqueue(startRoute);

        // while the queue isn't empty
        while (queue.Count > 0)
        {
            // take the path at the front of the queue(startRoute)
            List<Vertex<T>> route = queue.Dequeue();
            
            // get the last vertex of the path, which is where the path curently ends
            // inside [] - position of the last element, because we are counting from 0
            Vertex<T> currentGod = route[route.Count - 1];

            // has the path already reached the target
            if (currentGod == end)
            {
                return route;
            }

            // we already reached the end - drop the path
            if (!visited.Contains(currentGod))
            {   

                visited.Add(currentGod);

                List<Vertex<T>> neighbours = graph.GetNeighbouringVertices(currentGod);

                foreach(Vertex<T> neighbour in neighbours)
                {   
                    // make a copy, because each neighbour needs itw own path
                    List<Vertex<T>> newPath = new List<Vertex<T>>(route);
                    
                    // add a god to the copy
                    newPath.Add(neighbour);
                    // put the longer path in the queue
                    queue.Enqueue(newPath);
                }
            }
        }
        // if the queue is empty return an empty list
        return [];
    
    }
}
