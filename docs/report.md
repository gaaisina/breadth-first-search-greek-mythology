
# Report

Course: Data Structures and Algorithms

Student ID: CC251002

BCC Group: B

Name: Valeriia Gaisina

## Methodology: 
1. Data Structure Library
For the graph, I used the code we implemented in class, with an additional method - getNeighbouringVertices. It goes thriugh all the edges, collects every vertex on hte other end of an edge that touches the given vertex.
2. Algorithm Library
Contains the algorithm, uses the graph. Has two methods: BFS - the lagorithm implementation, returns every reachable vertex, closest first; findPath - returns the shortest path from one vertex to another.
3. Implementation.
Builds and prints out the graph, calls the algorithm functions. 

## Class diagram
![Class diagram](docs/class_diagram.jpeg)

## Additional Features
No additional features.

## Discussion/Conclusion
1. Using the generics across the whole project. I kept forgetting to specify the types and got a lot of errors, so I solved them by just adding the types. 
2. Back tracing. Was hard to understand how to implement. I would a tutorial on stackOverflow, had to adapt it from Python to C#.


## Reference: 
- Breadth First search:
    - https://en.wikipedia.org/wiki/Breadth-first_search
    - https://www.geeksforgeeks.org/dsa/        breadth-first-search-or-bfs-for-a-graph/
    - https://www.youtube.com/watch?v=1ETLBFMa4Y4

- Path tracing. https://stackoverflow.com/questions/8922060/how-to-trace-the-path-in-a-breadth-first-search
- The Olympian family tree. https://en.wikipedia.org/wiki/Family_tree_of_the_Greek_gods
- The Data structure library and Graph - lecture materials. 