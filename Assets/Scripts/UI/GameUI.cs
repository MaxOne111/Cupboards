using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject moveLoading;
    
    [SerializeField] private TMP_Dropdown levelDropdown;

    [SerializeField] private GameObject victoryPanel;
    
    [SerializeField] private Button restartButton;
    

    private SignalBus _signalBus;
    
    private readonly List<string> _levelFiles = new();

    [Inject]
    private void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<OnChipMoveStarted>(EnableLoading);
        _signalBus.Subscribe<OnChipMoveFinished>(DisableLoading);
        _signalBus.Subscribe<OnLevelCompleted>(ShowVictoryPanel);
    }

    private void Awake()
    {
        restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    private void Start()
    {
        LoadAllLevels();
        PopulateDropdown();

        levelDropdown.onValueChanged.RemoveAllListeners();
        levelDropdown.onValueChanged.AddListener(OnLevelSelected);
    }

    private void LoadAllLevels()
    {
        string levelsPath = Path.Combine(Application.streamingAssetsPath, "levels");
        if (!Directory.Exists(levelsPath))
        {
            Debug.LogError($"Levels folder not found: {levelsPath}");
            return;
        }

        _levelFiles.Clear();
        foreach (var file in Directory.GetFiles(levelsPath, "*.txt"))
            _levelFiles.Add(Path.GetFileName(file));
    }

    private void PopulateDropdown()
    {
        levelDropdown.ClearOptions();
        var options = new List<string> { "Выберите уровень..." };
        options.AddRange(_levelFiles);
        levelDropdown.AddOptions(options);
        levelDropdown.value = 0;
    }

    private void OnLevelSelected(int index)
    {
        if (index == 0) return;

        var selectedLevel = _levelFiles[index - 1];
        
        _signalBus.Fire(new OnLevelSelected($"levels/{selectedLevel}"));
        
        Debug.Log($"Selected level: {selectedLevel}");

        levelDropdown.gameObject.SetActive(false);
    }

    private void EnableLoading() => moveLoading.SetActive(true);
    private void DisableLoading() => moveLoading.SetActive(false);
    
    private void ShowVictoryPanel() => victoryPanel.SetActive(true);

    private void OnDisable()
    {
        _signalBus.Unsubscribe<OnChipMoveStarted>(EnableLoading);
        _signalBus.Unsubscribe<OnChipMoveFinished>(DisableLoading);
        levelDropdown.onValueChanged.RemoveListener(OnLevelSelected);
    }
}
