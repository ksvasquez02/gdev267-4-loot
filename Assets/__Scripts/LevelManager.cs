using UnityEngine;
using UnityEngine.SceneManagement;


public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    public int playerCount = 0;
    public string mainLevel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    public void LoadLevel(string scene)
    {
        SceneManager.LoadScene(scene);
    }

    public void LoadGame(int playerCount)
    {
        Instance.playerCount = playerCount;
        SceneManager.LoadScene(mainLevel);
    }
}
