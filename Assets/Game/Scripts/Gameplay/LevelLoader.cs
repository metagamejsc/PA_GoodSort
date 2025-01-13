using HAVIGAME;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoader {
    private GameObject root;
    private LevelController level;
    private LoadLevelOption option;
    private States state;
    
    public States State => state;
    public LevelController Level => level;

    public GameObject Root => root;

    public LevelLoader(LoadLevelOption option) {
        this.option = option;
        this.state = States.None;

        root = new GameObject($"Level Loader");
    }

    public void Load() {
        if (state == States.None) {
            LoadLevel();
        }
        else {
            //Log.Warning("[LevelLoader] The level has been loaded.");
        }
    }

    public void Destroy() {
        Object.Destroy(root);
    }

    private void LoadLevel() {
        state = States.Loading;

        LevelController levelPrefab = Resources.Load<LevelController>(option.Path);

        if (levelPrefab == null) {
            //Log.Error($"[LevelLoader] Load failed! Level path: {option.Path}");
            state = States.Failed;
        }
        else {
            level = Object.Instantiate(levelPrefab, root.transform);
            state = States.Completed;
        }
    }

    public enum States {
        None = 0,
        Loading = 1,
        Completed = 2,
        Failed = 3,
        Destroyed = 4,
    }
}

[System.Serializable]
public struct LoadLevelOption {
    [SerializeField] private string startScreen;
    [SerializeField] private string name;
    [SerializeField] private string path;
    [SerializeField] private int level;
    [SerializeField] private string wall;
    [SerializeField] private string piece;
    [SerializeField] private List<int> startupBoosters;

    public bool IsLevelTutorial => level == 0;
    public string StartScreen => startScreen;
    public string Name => name;
    public string Path => path;
    public int Level => level;
    public string Wall => wall;
    public string Piece => piece;
    public List<int> StartupBoosters => startupBoosters;

    public override string ToString() {
        return $"[LoadLevelOption] level= {level}, path= {path}";
    }

    public static LoadLevelOption Create(int level, List<int> boosters, string startScreen) {
        string path = string.Format("Levels/Level_{0}", level);

        LoadLevelOption option = new LoadLevelOption {
            startScreen = startScreen,
            name = ("Level"+level).ToString(),
            level = level,
            path = path,
            //wall = GameData.Model.EquippedWall,
            //piece = GameData.Model.EquippedPiece,
            startupBoosters = boosters,
        };

        return option;
    }

    public static LoadLevelOption CreateLevelTest(string levelName) {
        string path = string.Format("Levels/{0}", levelName);
        LoadLevelOption option = new LoadLevelOption {
            startScreen = "test",
            name = levelName,
            level = -1,
            path = path,
            //wall = GameData.Model.EquippedWall,
            //piece = GameData.Model.EquippedPiece,
            startupBoosters = new List<int>()
        };

        return option;
    }
}
