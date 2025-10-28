using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Zenject;

public class LevelLoadSystem : MonoBehaviour
{
    private SignalBus _signalBus;

    [Header("Field transform")]
    [SerializeField] private Transform field;
    
    [Header("Scaler")]
    [Min(1)]
    [SerializeField] private float _coordinateScaler;
    
    private readonly float _constScaleKoef = 0.01f;
    
    private Dictionary<int, Node> _nodes = new Dictionary<int, Node>();

    private List<int> _initialChipPositions = new List<int>();
    private List<int> _goalChipPositions = new List<int>();
    private List<Chip> _chips = new List<Chip>();

    private ChipFactory _chipFactory;
    private NodeFactory _nodeFactory;
    
    private string _path;
    
    private static readonly Color[] DefaultPalette = new Color[]
    {
        Color.yellow,
        Color.green,
        Color.blue,
        Color.purple,
        Color.red,
        Color.aquamarine,
        Color.pink,
        Color.orange, 
    };


    [Inject]
    private void Construct(SignalBus signalBus, ChipFactory chipFactory, NodeFactory nodeFactory)
    {
        _signalBus = signalBus;
        _chipFactory = chipFactory;
        _nodeFactory = nodeFactory;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<OnLevelSelected>(OnLevelSelected);
    }

    private void LoadLevel(string relativePath)
    {
        string fullPath = Path.Combine(Application.streamingAssetsPath, relativePath);
        if (!File.Exists(fullPath))
        {
            Debug.LogError($"TextLevelLoader: file not found: {fullPath}");
            return;
        }

        string[] rawLines = File.ReadAllLines(fullPath);
        
        List<string> lines = rawLines.Select(l => l.Trim())
                                     .Where(l => !string.IsNullOrEmpty(l))
                                     .ToList();
        
            int idx = 0;

            // 1) chips count
            if (idx >= lines.Count) 
                throw new FormatException("Missing chips count (line 1).");
            
            int chipsCount = ParserHelper.ParseIntLine(lines[idx++], "chips count");

            // 2) nodes count
            if (idx >= lines.Count) 
                throw new FormatException("Missing nodes count (line 2).");
            
            int nodesCount = ParserHelper.ParseIntLine(lines[idx++], "nodes count");
            
            if (nodesCount <= 0) 
                throw new FormatException("nodes count must be > 0");

            // 3) coords
            if (idx + nodesCount > lines.Count) 
                throw new FormatException("Not enough coordinate lines.");
            
            List<Vector2> coords = new List<Vector2>(nodesCount);
            
            for (int i = 0; i < nodesCount; i++, idx++)
            {
                Vector2 p = ParserHelper.ParseCoord(lines[idx], $"coord line {idx + 1}");
                coords.Add(p);
            }
            
            Vector2 center = Vector2.zero;
            
            foreach (var c in coords)
                center += c;
            center /= coords.Count;
            
            for (int i = 0; i < coords.Count; i++)
                coords[i] -= center;

            // 4) initial positions (chips)
            if (idx >= lines.Count) 
                throw new FormatException("Missing initial positions line.");
            
            _initialChipPositions = ParserHelper.ParseIndexList(lines[idx++]).ToList();

            // 5) goal positions
            if (idx >= lines.Count)
                throw new FormatException("Missing goal positions line.");
            
            _goalChipPositions = ParserHelper.ParseIndexList(lines[idx++]).ToList();

            // 6) edges count
            if (idx >= lines.Count) 
                throw new FormatException("Missing edges count line.");
            
            int edgesCount = ParserHelper.ParseIntLine(lines[idx++], "edges count");
            
            if (edgesCount < 0) 
                throw new FormatException("edges count must be >= 0");

            // 7) edges lines
            if (idx + edgesCount > lines.Count) 
                throw new FormatException("Not enough edge lines.");
            
            List<(int a, int b)> edges = new List<(int, int)>(edgesCount);
            
            for (int e = 0; e < edgesCount; e++, idx++)
            {
                var pair = ParserHelper.ParsePair(lines[idx], $"edge line {idx + 1}");
                edges.Add(pair);
            }
            
            Debug.Log($"TextLevelLoader: parsed chips={chipsCount}, nodes={nodesCount}, edges={edges.Count}");
            
            _nodes.Clear();
            
            for (int i = 0; i < coords.Count; i++)
            {
                int nodeId = i + 1;
                
                Vector2 p = coords[i] * _constScaleKoef * _coordinateScaler;
                
                Node node = _nodeFactory.Create(new Vector3(p.x, p.y, 0f), Quaternion.identity, field);
                
                if (node == null)
                {
                    Debug.LogError("NodePrefab must contain Node component!");
                    Destroy(node.gameObject);
                    return;
                }
                node.SetID(nodeId);
                
                _nodes[nodeId] = node;
            }
            
            foreach (var edge in edges)
            {
                int a = edge.a, b = edge.b;
                if (!_nodes.ContainsKey(a) || !_nodes.ContainsKey(b))
                {
                    Debug.LogWarning($"Edge references unknown node: {a},{b} — skipping.");
                    continue;
                }
                var nodeA = _nodes[a];
                var nodeB = _nodes[b];
                
                if (!nodeA.Neighbors.Contains(nodeB)) nodeA.AddNeighbor(nodeB);
                if (!nodeB.Neighbors.Contains(nodeA)) nodeB.AddNeighbor(nodeA);
            }
            
            int spawn = Math.Min(chipsCount, _initialChipPositions.Count);
            
            for (int i = 0; i < spawn; i++)
            {
                int nodeIndex = _initialChipPositions[i];
                
                if (!_nodes.TryGetValue(nodeIndex, out var startNode))
                {
                    Debug.LogWarning($"Initial chip index {nodeIndex} not found — skipping chip #{i}");
                    continue;
                }

                Chip chip = _chipFactory.Create(startNode.Position, Quaternion.identity, field);
                
                if (chip == null)
                {
                    Debug.LogError("ChipPrefab must contain Chip component!");
                    Destroy(chip.gameObject);
                    return;
                }

                Color col = DefaultPalette[i % DefaultPalette.Length];
                
                chip.Init($"chip_{i + 1}", col, startNode);
                
                _chips.Add(chip);
            }
            
            _signalBus.Fire(new OnLevelLoaded(_nodes, _goalChipPositions, _chips));
            
            Debug.Log("TextLevelLoader: level instantiated successfully.");
    }

    private void OnLevelSelected(OnLevelSelected message)
    {
        LoadLevel(message.Path);
    }
    
    private void OnDisable()
    {
        _signalBus.Unsubscribe<OnLevelSelected>(OnLevelSelected);
    }

}