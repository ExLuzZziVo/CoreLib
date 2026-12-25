#region

using System;
using System.Collections.Generic;
using System.Linq;
using CoreLib.CORE.Helpers.StringHelpers;

#endregion

namespace CoreLib.CORE.Types.Graph
{
    public class Graph<T>
    {
        private readonly List<Edge<T>> _edges = [];
        private readonly List<Node<T>> _nodes = [];

        /// <summary>
        /// All nodes in the graph
        /// </summary>
        public Node<T>[] Nodes => _nodes.ToArray();

        /// <summary>
        /// All edges in the graph
        /// </summary>
        public Edge<T>[] Edges => _edges.ToArray();

        /// <summary>
        /// Calculates the number of steps from the specified node to every reachable node
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="isDirectionIgnored">
        /// If True, directed edges may also be traversed backwards, decrementing the step count by 1.
        /// Forward and undirected edges always increment the step count by 1
        /// </param>
        /// <returns>A dictionary mapping each reachable node to its relative step count from <paramref name="startNode"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="startNode"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="startNode"/> does not exist in the graph</exception>
        public Dictionary<Node<T>, int> CalculateSteps(Node<T> startNode, bool isDirectionIgnored = false)
        {
            EnsureNodeExists(startNode, nameof(startNode));

            var result = new Dictionary<Node<T>, int>
            {
                [startNode] = 0
            };

            var queue = new Queue<Node<T>>();
            queue.Enqueue(startNode);

            var pendingReverse = isDirectionIgnored ? new List<Node<T>>() : null;

            while (queue.Count > 0)
            {
                var currentNode = queue.Dequeue();
                var currentStep = result[currentNode];

                pendingReverse?.Clear();

                foreach (var item in GetNeighbors(currentNode, isDirectionIgnored))
                {
                    if (result.ContainsKey(item.NeighborNode))
                    {
                        continue;
                    }

                    if (item.IsDirectionIgnored)
                    {
                        pendingReverse!.Add(item.NeighborNode);
                    }
                    else
                    {
                        result[item.NeighborNode] = currentStep + 1;

                        queue.Enqueue(item.NeighborNode);
                    }
                }

                if (isDirectionIgnored)
                {
                    foreach (var prevNode in pendingReverse.Where(prevNode => !result.ContainsKey(prevNode)))
                    {
                        result[prevNode] = currentStep - 1;

                        queue.Enqueue(prevNode);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Finds the shortest path between the specified starting and destination nodes using Dijkstra's algorithm
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <param name="targetNode">Destination node</param>
        /// <param name="isDirectionIgnored">If True, directed edges are treated as bidirectional during pathfinding</param>
        /// <returns>
        /// An ordered array of nodes from <paramref name="startNode"/> to <paramref name="targetNode"/> inclusive, or an empty array if no path exists
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="startNode"/> or <paramref name="targetNode"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="startNode"/> or <paramref name="targetNode"/> does not exist in the graph</exception>
        public Node<T>[] FindPath(Node<T> startNode, Node<T> targetNode, bool isDirectionIgnored = false)
        {
            EnsureNodeExists(startNode, nameof(startNode));
            EnsureNodeExists(targetNode, nameof(targetNode));

            if (startNode == targetNode)
            {
                return [startNode];
            }

            var distances = new Dictionary<Node<T>, long>(_nodes.Count) { [startNode] = 0 };
            var predecessor = new Dictionary<Node<T>, Node<T>>(_nodes.Count);

#if NET6_0_OR_GREATER
            var queue = new PriorityQueue<Node<T>, long>();
#else
            var queue = new MinPriorityQueue<Node<T>>();
#endif

            queue.Enqueue(startNode, 0);

            while (queue.TryDequeue(out var current, out var currentDistance))
            {
                if (currentDistance > distances[current])
                {
                    continue;
                }

                if (current == targetNode)
                {
                    break;
                }

                foreach (var item in GetNeighbors(current, isDirectionIgnored))
                {
                    var newDistance = currentDistance + item.Edge.Weight;

                    if (!distances.TryGetValue(item.NeighborNode, out var knownDistance) || newDistance < knownDistance)
                    {
                        distances[item.NeighborNode] = newDistance;
                        predecessor[item.NeighborNode] = current;

                        queue.Enqueue(item.NeighborNode, newDistance);
                    }
                }
            }

            if (!predecessor.ContainsKey(targetNode))
            {
                return [];
            }

            var result = new List<Node<T>>(predecessor.Count);
            var step = targetNode;

            while (step != startNode)
            {
                result.Add(step);
                step = predecessor[step];
            }

            result.Add(startNode);
            result.Reverse();

            return result.ToArray();
        }

        /// <summary>
        /// Returns all parent nodes reachable by traversing incoming and undirected edges backwards from the specified node,
        /// and including that node itself
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <returns>An array of parent nodes, including <paramref name="startNode"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="startNode"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="startNode"/> does not exist in the graph</exception>
        public Node<T>[] GetAllPreviousNodes(Node<T> startNode)
        {
            return GetAllNodesByDirection(startNode, false);
        }

        /// <summary>
        /// Returns all child nodes reachable by traversing outgoing and undirected edges forward from the specified node,
        /// and including that node itself
        /// </summary>
        /// <param name="startNode">Starting node</param>
        /// <returns>An array of child nodes, including <paramref name="startNode"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="startNode"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="startNode"/> does not exist in the graph</exception>
        public Node<T>[] GetAllNextNodes(Node<T> startNode)
        {
            return GetAllNodesByDirection(startNode, true);
        }

        private Node<T>[] GetAllNodesByDirection(Node<T> startNode, bool isForwardDirection)
        {
            EnsureNodeExists(startNode, nameof(startNode));

            var visited = new HashSet<Node<T>>();
            var stack = new Stack<Node<T>>(_nodes.Count);

            stack.Push(startNode);

            while (stack.Count > 0)
            {
                var currentNode = stack.Pop();

                if (!visited.Add(currentNode))
                {
                    continue;
                }

                var relatedNodes = isForwardDirection
                    ? GetNodeNeighborsInternal(currentNode, false)
                    : GetNodesPreviousNodesInternal(currentNode, false);

                foreach (var rn in relatedNodes)
                {
                    if (!visited.Contains(rn))
                    {
                        stack.Push(rn);
                    }
                }
            }

            return visited.ToArray();
        }

        private readonly struct Neighbor
        {
            public Neighbor(Node<T> neighborNode, Edge<T> edge, bool isDirectionIgnored)
            {
                NeighborNode = neighborNode;
                Edge = edge;
                IsDirectionIgnored = isDirectionIgnored;
            }

            public Node<T> NeighborNode { get; }

            public Edge<T> Edge { get; }

            public bool IsDirectionIgnored { get; }
        }

        #region Nodes

        /// <summary>
        /// Adds a specified node to the graph
        /// </summary>
        /// <param name="node">Node to add</param>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null</exception>
        /// <exception cref="ArgumentException">A node with the same label already exists in the graph</exception>
        public void AddNode(Node<T> node)
        {
            if (node == null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            if (_nodes.Contains(node))
            {
                throw new ArgumentException($"The node '{node.Label}' is already in graph.", nameof(node));
            }

            _nodes.Add(node);
        }

        /// <summary>
        /// Creates a new node with the specified data and label and adds it to the graph
        /// </summary>
        /// <param name="data">Data payload for the new node</param>
        /// <param name="label">Unique non-empty label for the new node</param>
        /// <returns>The created and added node</returns>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> is null, or <paramref name="label"/> is null, empty, or whitespace</exception>
        /// <exception cref="ArgumentException">A node with the same label already exists in the graph</exception>
        public Node<T> AddNode(T data, string label)
        {
            var node = new Node<T>(data, label);

            AddNode(node);

            return node;
        }

        /// <summary>
        /// Adds nodes to the graph
        /// </summary>
        /// <param name="nodes">Sequence of nodes to add</param>
        /// <exception cref="ArgumentNullException"><paramref name="nodes"/> or any element in it is null</exception>
        /// <exception cref="ArgumentException">Any node already exists in the graph</exception>
        public void AddNodes(IEnumerable<Node<T>> nodes)
        {
            if (nodes == null)
            {
                throw new ArgumentNullException(nameof(nodes));
            }

            foreach (var n in nodes)
            {
                AddNode(n);
            }
        }

        /// <summary>
        /// Removes the specified node and all edges connected to it from the graph
        /// </summary>
        /// <param name="node">Node to remove</param>
        /// <returns>True if the node was found and removed</returns>
        public bool RemoveNode(Node<T> node)
        {
            if (node == null || !_nodes.Remove(node))
            {
                return false;
            }

            _edges.RemoveAll(e => e.Source == node || e.Target == node);

            return true;
        }

        /// <summary>
        /// Removes the node with the specified label and all edges connected to it from the graph
        /// </summary>
        /// <param name="label">Label of the node to remove</param>
        /// <returns>True if the node was found and removed</returns>
        /// <exception cref="ArgumentNullException"><paramref name="label"/> is null, empty, or whitespace</exception>
        public bool RemoveNode(string label)
        {
            if (label.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(label));
            }

            var node = _nodes.FirstOrDefault(n => string.Equals(n.Label, label, StringComparison.Ordinal));

            return RemoveNode(node);
        }

        /// <summary>
        /// Returns all neighboring nodes directly reachable from the specified node
        /// </summary>
        /// <param name="node">Target node</param>
        /// <param name="isDirectionIgnored">If True, incoming directed edges are also included</param>
        /// <returns>An array of neighbor nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="node"/> does not exist in the graph</exception>
        public Node<T>[] GetNodeNeighbors(Node<T> node, bool isDirectionIgnored = false)
        {
            EnsureNodeExists(node, nameof(node));

            return GetNodeNeighborsInternal(node, isDirectionIgnored).ToArray();
        }

        /// <summary>
        /// Returns all neighboring nodes directly reachable from the node with the specified label
        /// </summary>
        /// <param name="label">Label of the target node</param>
        /// <param name="isDirectionIgnored">If True, incoming directed edges are also included</param>
        /// <returns>An array of neighbor nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="label"/> is null, empty, or whitespace</exception>
        /// <exception cref="InvalidOperationException">No node with the specified <paramref name="label"/> exists in the graph</exception>
        public Node<T>[] GetNodeNeighbors(string label, bool isDirectionIgnored = false)
        {
            var node = GetNodeOrThrow(label);

            return GetNodeNeighborsInternal(node, isDirectionIgnored).ToArray();
        }

        private IEnumerable<Neighbor> GetNeighbors(Node<T> node, bool isDirectionIgnored)
        {
            foreach (var e in _edges)
            {
                if (e.Source == node)
                {
                    yield return new Neighbor(e.Target, e, false);
                }
                else if (e.Target == node && (!e.IsDirected || isDirectionIgnored))
                {
                    yield return new Neighbor(e.Source, e, e.IsDirected);
                }
            }
        }

        private IEnumerable<Node<T>> GetNodeNeighborsInternal(Node<T> node, bool isDirectionIgnored)
        {
            var neighbors = new HashSet<Node<T>>();

            foreach (var item in GetNeighbors(node, isDirectionIgnored))
            {
                if (neighbors.Add(item.NeighborNode))
                {
                    yield return item.NeighborNode;
                }
            }
        }

        /// <summary>
        /// Returns all child nodes reachable via outgoing and undirected edges from the specified node
        /// </summary>
        /// <param name="node">Target node</param>
        /// <param name="isDirectionIgnored">If True, incoming directed edges are also included</param>
        /// <returns>An array of child nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="node"/> does not exist in the graph</exception>
        public Node<T>[] GetNodesNextNodes(Node<T> node, bool isDirectionIgnored = false)
        {
            EnsureNodeExists(node, nameof(node));

            return GetNodeNeighborsInternal(node, isDirectionIgnored).ToArray();
        }

        /// <summary>
        /// Returns all child nodes reachable from the node with the specified label
        /// </summary>
        /// <param name="label">Label of the target node</param>
        /// <param name="isDirectionIgnored">If True, incoming directed edges are also included</param>
        /// <returns>An array of child nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="label"/> is null, empty, or whitespace</exception>
        /// <exception cref="InvalidOperationException">No node with the specified <paramref name="label"/> exists in the graph</exception>
        public Node<T>[] GetNodesNextNodes(string label, bool isDirectionIgnored = false)
        {
            var node = GetNodeOrThrow(label);

            return GetNodeNeighborsInternal(node, isDirectionIgnored).ToArray();
        }

        /// <summary>
        /// Returns all parent nodes connected via incoming and undirected edges to the specified node
        /// </summary>
        /// <param name="node">Target node</param>
        /// <param name="isDirectionIgnored">If True, outgoing directed edges are also included</param>
        /// <returns>An array of parent nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null</exception>
        /// <exception cref="InvalidOperationException"><paramref name="node"/> does not exist in the graph</exception>
        public Node<T>[] GetNodesPreviousNodes(Node<T> node, bool isDirectionIgnored = false)
        {
            EnsureNodeExists(node, nameof(node));

            return GetNodesPreviousNodesInternal(node, isDirectionIgnored).ToArray();
        }

        /// <summary>
        /// Returns all parent nodes connected to the node with the specified label
        /// </summary>
        /// <param name="label">Label of the target node</param>
        /// <param name="isDirectionIgnored">If True, outgoing directed edges are also included</param>
        /// <returns>An array of parent nodes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="label"/> is null, empty, or whitespace</exception>
        /// <exception cref="InvalidOperationException">No node with the specified <paramref name="label"/> exists in the graph</exception>
        public Node<T>[] GetNodesPreviousNodes(string label, bool isDirectionIgnored = false)
        {
            var node = GetNodeOrThrow(label);

            return GetNodesPreviousNodesInternal(node, isDirectionIgnored).ToArray();
        }

        private IEnumerable<Node<T>> GetNodesPreviousNodesInternal(Node<T> node, bool isDirectionIgnored)
        {
            var ancestors = new HashSet<Node<T>>();

            foreach (var edge in _edges)
            {
                if (edge.Target == node)
                {
                    if (ancestors.Add(edge.Source))
                    {
                        yield return edge.Source;
                    }
                }
                else if (edge.Source == node && (!edge.IsDirected || isDirectionIgnored))
                {
                    if (ancestors.Add(edge.Target))
                    {
                        yield return edge.Target;
                    }
                }
            }
        }

        private void EnsureNodeExists(Node<T> node, string paramName)
        {
            if (node == null)
            {
                throw new ArgumentNullException(paramName);
            }

            if (!_nodes.Contains(node))
            {
                throw new ArgumentException($"The node '{node.Label}' doesn't exist in graph.", paramName);
            }
        }

        private Node<T> GetNodeOrThrow(string label)
        {
            if (label.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(label));
            }

            var node = _nodes.FirstOrDefault(n => string.Equals(n.Label, label, StringComparison.Ordinal));

            if (node == null)
            {
                throw new ArgumentException($"The node '{label}' doesn't exist in graph.", nameof(label));
            }

            return node;
        }

        #endregion

        #region Edges

        /// <summary>
        /// Adds a specified edge to the graph, automatically adding its source and target nodes if they are not already present
        /// </summary>
        /// <param name="edge">Edge to add</param>
        /// <exception cref="ArgumentNullException"><paramref name="edge"/> is null</exception>
        /// <exception cref="ArgumentException">An equal edge already exists in the graph</exception>
        public void AddEdge(Edge<T> edge)
        {
            if (edge == null)
            {
                throw new ArgumentNullException(nameof(edge));
            }

            if (_edges.Contains(edge))
            {
                throw new ArgumentException($"The edge '{edge}' is already in graph.", nameof(edge));
            }

            if (!_nodes.Contains(edge.Source))
            {
                _nodes.Add(edge.Source);
            }

            if (!_nodes.Contains(edge.Target))
            {
                _nodes.Add(edge.Target);
            }

            _edges.Add(edge);
        }

        /// <summary>
        /// Creates a new edge connecting specified source and target and adds it to the graph
        /// </summary>
        /// <param name="source">Source node</param>
        /// <param name="target">Target node</param>
        /// <param name="isDirected">True for a directed edge</param>
        /// <param name="label">Optional edge label</param>
        /// <param name="weight">Positive edge weight. Default value: 1</param>
        /// <returns>The created and added edge</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="target"/> is null</exception>
        /// <exception cref="ArgumentException"><paramref name="source"/> equals <paramref name="target"/>, or an equal edge already exists in the graph</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="weight"/> is less than 1</exception>
        public Edge<T> AddEdge(Node<T> source, Node<T> target, bool isDirected = false, string label = null,
            int weight = 1)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var edge = new Edge<T>(source, target, isDirected, label, weight);

            AddEdge(edge);

            return edge;
        }

        /// <summary>
        /// Adds edges to the graph
        /// </summary>
        /// <param name="edges">Sequence of edges to add</param>
        /// <exception cref="ArgumentNullException"><paramref name="edges"/> or any element in it is null</exception>
        /// <exception cref="ArgumentException">Any edge already exists in the graph</exception>
        public void AddEdges(IEnumerable<Edge<T>> edges)
        {
            if (edges == null)
            {
                throw new ArgumentNullException(nameof(edges));
            }

            foreach (var e in edges)
            {
                AddEdge(e);
            }
        }

        /// <summary>
        /// Removes the specified edge from the graph
        /// </summary>
        /// <param name="edge">Edge to remove</param>
        /// <returns>True if the edge was found and removed</returns>
        public bool RemoveEdge(Edge<T> edge)
        {
            if (edge == null)
            {
                return false;
            }

            return _edges.Remove(edge);
        }

        #endregion
    }
}
