using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    public LootConfig defaultConfig;

    public string mainLevel;
    public string titleScreen;

    private void Start()
    {
        LootConfig config = Instantiate(defaultConfig);
        config.Init();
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
        LootConfig.PLAYER_COUNT = defaultConfig.playerCount;
        LoadLevel(titleScreen);
    }
}
