using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class CheckChipPositionsSystem : IDisposable
{
    private readonly SignalBus _signalBus;
    
    private Dictionary<int, Node> _nodes;
    
    private List<Chip> _chips;
    private List<int> _goalChipPositions;

    public CheckChipPositionsSystem(SignalBus signalBus)
    {
        _signalBus = signalBus;
        
        _signalBus.Subscribe<OnLevelLoaded>(OnLevelLoaded);
        _signalBus.Subscribe<OnChipMoveFinished>(CheckChipsInGoalPositions);
    }

    private void OnLevelLoaded(OnLevelLoaded message)
    {
        _nodes = message.Nodes;
        _goalChipPositions = message.GoalChipPositions;
        _chips = message.Chips;
    }

    private void CheckChipsInGoalPositions()
    {
        if (_chips == null || _goalChipPositions == null || _nodes == null)
            return;

        bool allInGoal = _chips
            .Select((chip, index) => new { chip, goalNodeId = _goalChipPositions[index] })
            .All(x => _nodes.TryGetValue(x.goalNodeId, out Node goalNode) && x.chip.CurrentNode == goalNode);

        Debug.Log("Checking chip positions...");
        
        if (allInGoal)
        {
            _signalBus.Fire(new OnLevelCompleted());
            Debug.Log("VICTORY");
        }
            
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<OnLevelLoaded>(OnLevelLoaded);
        _signalBus.Unsubscribe<OnChipMoveFinished>(CheckChipsInGoalPositions);
    }
}