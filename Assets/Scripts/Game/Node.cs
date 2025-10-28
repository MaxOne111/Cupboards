using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour, ICreatable
{
    [Header("Highlight")]
    [SerializeField] private GameObject highlightRing;
    
    private int _id;
    
    private Chip _occupied;
    
    private readonly List<Node> _neighbours = new List<Node>();
    
    
    public bool IsOccupied => _occupied != null;
    
    public Chip OccupiedBy => _occupied;
    
    public int Id => _id;
    public IReadOnlyList<Node> Neighbors => _neighbours;
    public Vector3 Position => transform.position;
    

    public void SetOccupied(Chip chip) => _occupied = chip;
    public void ClearOccupied() => _occupied = null;
    public void SetID(int id) => _id = id;
    public void AddNeighbor(Node n) => _neighbours.Add(n);
    public void ShowHighlight(bool on)
    {
        if (highlightRing) 
            highlightRing.SetActive(on);
    }
}