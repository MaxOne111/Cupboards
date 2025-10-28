using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class SceneInstaller : MonoInstaller
{
    [Header("Prefabs")]
    [SerializeField] private Chip chipPrefab;
    [SerializeField] private Node nodePrefab;
    
    public override void InstallBindings()
    {
        InstallInput();
        InstallFactories();
        InstallSystems();
        InstallSignals();
    }

    private void InstallInput()
    {
        Container.Bind<IInput>().To<MouseInput>().AsSingle();
    }

    private void InstallFactories()
    {
        Container.BindFactory<Chip, ChipFactory>()
            .FromComponentInNewPrefab(chipPrefab)
            .AsSingle(); 
        
        Container.BindFactory<Node, NodeFactory>()
            .FromComponentInNewPrefab(nodePrefab)
            .AsSingle(); 
    }

    private void InstallSystems()
    {
        Container.Bind<CheckChipPositionsSystem>().AsSingle().NonLazy();
    }

    private void InstallSignals()
    {
        SignalBusInstaller.Install(Container);

        Container.DeclareSignal<OnChipMoveStarted>();
        Container.DeclareSignal<OnChipMoveFinished>();
        Container.DeclareSignal<OnLevelSelected>();
        Container.DeclareSignal<OnLevelLoaded>();
        Container.DeclareSignal<OnLevelCompleted>();
    }
}

public struct OnChipMoveStarted{}
public struct OnChipMoveFinished{}

public struct OnLevelSelected
{
    public string Path { get; private set; }
    
    public OnLevelSelected(string path) => Path = path;
}
public struct OnLevelLoaded
{
    public Dictionary<int, Node> Nodes { get; private set; }
    public List<int> GoalChipPositions {get; private set;}
    public List<Chip> Chips {get; private set;}
    
    public OnLevelLoaded(Dictionary<int, Node> nodes,  List<int> goalChipPositions,  List<Chip> chips)
    {
        Nodes = nodes;
        GoalChipPositions = goalChipPositions;
        Chips = chips;
    }
}

public struct OnLevelCompleted { }