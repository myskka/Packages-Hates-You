using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Process,
        Paused,
        Over

    }

    [Header("State")]
    public GameState currState { get; private set; } = GameState.Process;

    [Header("References")]
    [SerializeField] private LevelData levelData;
    public int scorePoints { get; private set; }
    public float roadCurrentProgress;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Time.timeScale = 1f;
    }

    public void Update()
    {
        roadInProgress();
    }
    public void roadInProgress()
    {
        roadCurrentProgress += Time.deltaTime;

        if (roadCurrentProgress >= levelData.roadMaxProgress)
        {
            Debug.Log("Finished the current Level!");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
