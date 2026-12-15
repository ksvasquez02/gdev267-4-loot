using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    public LootConfig defaultConfig;

    public string mainLevel;
    public string titleScreen;

    private void Start()
    {
        LootConfig.PLAYER_COUNT = defaultConfig.playerCount;
        defaultConfig.Init();
    }

    public void LoadLevel(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void LoadGame(int playerCount)
    {
        LootConfig.PLAYER_COUNT = playerCount;
        LoadLevel(mainLevel);
    }

    public void LoadTitle()
    {
        LoadLevel(titleScreen);
    }
}
