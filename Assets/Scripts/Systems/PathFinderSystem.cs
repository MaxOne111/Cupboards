using System.Collections.Generic;

public static class PathFinderSystem
{
    public static List<Node> FindPath(Node start, Node target)
    {
        if (start == null || target == null) 
            return null;
        
        Queue<Node> nodes = new Queue<Node>();
        
        Dictionary<Node, Node> parent = new Dictionary<Node, Node>();
        
        nodes.Enqueue(start);
        
        parent[start] = null;

        while (nodes.Count > 0)
        {
            Node cur = nodes.Dequeue();
            
            if (cur == target) 
                break;
            
            foreach (var neighborNode in cur.Neighbors)
            {
                if (parent.ContainsKey(neighborNode)) 
                    continue;
                
                if (neighborNode.IsOccupied && neighborNode != target) 
                    continue;
                
                parent[neighborNode] = cur;
                
                nodes.Enqueue(neighborNode);
            }
        }

        if (!parent.ContainsKey(target)) 
            return null;

        List<Node> path = new List<Node>();
        
        Node node = target;
        
        while (node != null && node != start)
        {
            path.Add(node);
            node = parent[node];
        }
        path.Reverse();
        
        return path;
    }
    
    public static List<Node> ReachableNodes(Node start)
    {
        var list = new List<Node>();
        
        if (start == null) 
            return list;
        
        Queue<Node> nodes = new Queue<Node>();
        
        HashSet<Node> visited = new HashSet<Node>();
        
        nodes.Enqueue(start);
        
        visited.Add(start);

        while (nodes.Count > 0)
        {
            var cur = nodes.Dequeue();
            foreach (var neighborNode in cur.Neighbors)
            {
                if (visited.Contains(neighborNode)) 
                    continue;
                
                if (neighborNode.IsOccupied) 
                    continue;
                
                visited.Add(neighborNode);
                
                nodes.Enqueue(neighborNode);
                
                list.Add(neighborNode);
            }
        }
        return list;
    }
}