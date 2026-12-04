using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelDetect : MonoBehaviour
{
    [Header("Level Detection to Change Music")]
    [SerializeField] public string songName;

    [Header("Scene Attributes")]
    [SerializeField] private string currentLevelName;
    [SerializeField] private int currentLevelIndex;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentLevelName = SceneManager.GetActiveScene().name;
        currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        currentLevelName = scene.name;
        currentLevelIndex = scene.buildIndex;
        CurrentLevel();
    }

    void CurrentLevel()
    {
        if(AudioManager.instance != null && !string.IsNullOrWhiteSpace(songName))
        {
            AudioManager.instance?.StopMusic();
            AudioManager.instance?.PlayMusic(songName);
            Debug.Log("Playing music: " + songName);
        }
        else
        {
            Debug.Log("AudioManager instance is null or songName is empty.");
        }
    }
}
