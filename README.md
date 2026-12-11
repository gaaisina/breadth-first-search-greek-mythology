## About The Project
This project implements the Breadth-First Search(BFS) algorithm in C# and uses it on a family tree graph of Greek gods.

In the graph each god is a vertex and relation is an edge. The direct relationships are entered, and then the BFS executes two functions to find:
- Who is connected to a god? BFS lists all the reachable vertices, direct realtives come first.
- How are the two gods connected? BFS finds the shortest chain of relatioinships.

The BFS algorithm is written without any external libraries.

## Built With
- C#
- .NET 10
- In Visual Studio Code

## Getting Started
### Prerequisites
- .NET 10 SDK
### Installation
1. Open the terminal in the top project folder.
2. Build the project
 ```
   dotnet build BFSImplementation

 ```
3. Go to
 ```
    cd .\BFSImplementation\
 ```
4. Run the program
 ```
    dotnet run
    
 ```
### Usage
The project can be used to discover different realtions between the members of the Olympian family. Users can also add additional gods, titans, to see how they through which members they are related. 

## Roadmap 
Implemented: 
    1. Data Structure Library - the graph class, the vertices and edges.
    2. Algorithm Library - the Breadth First search algorithm and the relation trace back method.
    3. BFSImplementation - The graph is initialized, BFS and realtionSearch tested.
Plans for future:
Implement the user input feature so that the application is more interactive. Maybe create the character classes or other additional features (parent of, married to).
