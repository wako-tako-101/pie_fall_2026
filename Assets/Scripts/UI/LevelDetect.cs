using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelDetect : MonoBehaviour
{
    [Header("Level Detection to Change Music")]
    [SerializeField] private string songName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(AudioManager.instance != null && !string.IsNullOrWhiteSpace(songName))
        {
            AudioManager.instance?.PlayMusic(songName);
            Debug.Log("Playing music: " + songName);
        }
        else
        {
            Debug.Log("AudioManager instance is null or songName is empty.");
        }
        
    }
}
