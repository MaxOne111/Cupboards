using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

public class InputController : MonoBehaviour
{
    private SignalBus _signalBus;
    
    private Camera _mainCamera;
    
    private Chip _selected;
    
    private List<Node> _lastHighlighted = new List<Node>();
    
    private IInput _input;
    
    private bool _canClick = true;

    private float _scaler = 1.25f;


    [Inject]
    private void Construct(SignalBus signalBus, IInput input)
    {
        _signalBus = signalBus;
        _input = input;
    }
    
    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<OnChipMoveStarted>(DisableInput);
        _signalBus.Subscribe<OnChipMoveFinished>(EnableInput);
    }

    private void Update()
    {
        if (_input.GetInput() && _canClick)
            TrackInput();
    }

    private void TrackInput()
    {
            Vector2 wp = _mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(wp, Vector2.zero);
            if (hit.collider != null)
            {
                Chip chip = hit.collider.GetComponentInParent<Chip>();
                if (chip != null)
                {
                    SelectChip(chip);
                    return;
                }
                Node node = hit.collider.GetComponentInParent<Node>();
                if (node != null && _selected != null)
                {
                    if (_lastHighlighted.Contains(node))
                    {
                        var path = PathFinderSystem.FindPath(_selected.CurrentNode, node);
                        if (path != null) _selected.MoveAlongPath(path);
                        ClearSelection();
                        return;
                    }
                }
            }
            ClearSelection();
    }

    private void SelectChip(Chip chip)
    {
        ClearSelection();
        _selected = chip;
        chip.transform.localScale = Vector3.one * _scaler;
        
        var reachable = PathFinderSystem.ReachableNodes(chip.CurrentNode);
        foreach (var n in reachable)
        {
            n.ShowHighlight(true);
            _lastHighlighted.Add(n);
        }
    }

    private void ClearSelection()
    {
        if (_selected != null) _selected.transform.localScale = Vector3.one;
        foreach (var n in _lastHighlighted) n.ShowHighlight(false);
        _lastHighlighted.Clear();
        _selected = null;
    }

    private void EnableInput() => _canClick = true;
    private void DisableInput() => _canClick = false;
    
    private void OnDisable()
    {
        _signalBus.Unsubscribe<OnChipMoveStarted>(DisableInput);
        _signalBus.Unsubscribe<OnChipMoveFinished>(EnableInput);
    }
}