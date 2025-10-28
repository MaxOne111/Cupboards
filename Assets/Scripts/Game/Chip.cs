using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(SpriteRenderer))]
public class Chip : MonoBehaviour, ICreatable
{
    private SignalBus _signalBus;
    
    [SerializeField] private ChipConfig config;
    
    private string _id;

    private Transform _transform;
    
    private SpriteRenderer _sr;
    
    private CancellationTokenSource _moveCts;
    
    private Tween _moveTween;
    
    
    public Node CurrentNode { get; private set; }

    
    [Inject]
    private void Construct(SignalBus signalBus, IInput input)
    {
        _signalBus = signalBus;
    }
    
    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _transform = transform;
    }

    public void Init(string id, Color color, Node startNode)
    {
        _id = id;
        _sr.color = color;
        SetToNodeInstant(startNode);
    }

    private void SetToNodeInstant(Node node)
    {
        if (CurrentNode != null)
            CurrentNode.ClearOccupied();

        CurrentNode = node;
        _transform.position = node.Position;
        node.SetOccupied(this);
    }

    public void MoveAlongPath(List<Node> path)
    {
        _moveCts?.Cancel();
        _moveCts = new CancellationTokenSource();

        MoveAlongPathAsync(path, _moveCts.Token).Forget();
    }

    private async UniTaskVoid MoveAlongPathAsync(List<Node> path, CancellationToken token)
    {
        if (path == null || path.Count == 0)
            return;

        if (CurrentNode != null)
            CurrentNode.ClearOccupied();
        
        _moveTween?.Kill();
        
        _signalBus.Fire(new OnChipMoveStarted());

        foreach (var node in path)
        {
            if (token.IsCancellationRequested)
                return;

            Vector3 target = node.Position;
            float distance = Vector3.Distance(_transform.position, target);
            float duration = distance / config.MoveSpeed;

            _moveTween = transform.DOMove(target, duration)
                .SetEase(Ease.Linear);

            try
            {
                await UniTask.WaitUntil(
                    () => _moveTween == null || !_moveTween.IsActive() || _moveTween.IsComplete(),
                    cancellationToken: token);
            }
            catch (OperationCanceledException)
            {
                _moveTween?.Kill();
                _moveTween = null;
                return;
            }
        }
        
        CurrentNode = path[^1];
        CurrentNode.SetOccupied(this);
        
        _signalBus.Fire(new OnChipMoveFinished());
    }

    private void OnDestroy()
    {
        _moveCts?.Cancel();
        _moveCts?.Dispose();
        _moveTween?.Kill();
    }
}