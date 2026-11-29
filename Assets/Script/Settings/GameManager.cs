using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Slider progressSlider;
    public TMP_Text progressLabel;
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
    public PackageData package;
    public int scorePoints { get; private set; }
    public float roadCurrentProgress;
    [Header("UI")]
    [SerializeField] private GameObject HealthContainer;
    [SerializeField] private Texture HealthDefault;
    [SerializeField] private Texture HealthDamaged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (package.HealthDefault) HealthDefault = package.HealthDefault;
        if (package.HealthDamaged) HealthDamaged = package.HealthDamaged;

        SetUpHealthBar();

        progressSlider.maxValue = levelData.roadMaxProgress;
        Time.timeScale = 1f;
    }

    public void Update()
    {
        roadInProgress();
    }
    public void roadInProgress()
    {
        roadCurrentProgress += Time.deltaTime;

        progressSlider.value = roadCurrentProgress;

        String progressText = ($"Progress: {roadCurrentProgress:0} | {levelData.roadMaxProgress:0}");
        progressLabel.text = progressText;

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


    //-------------------------------------------------------------------

    public List<RawImage> sprites = new List<RawImage>();
    private void SetUpHealthBar()
    {
        for (int i = 1; i < package.maxHealth; i++)
        {
            GameObject healthSprite = new GameObject("healthSprite01");
            healthSprite.transform.SetParent(HealthContainer.transform);

            RawImage healthImage = healthSprite.AddComponent<RawImage>();
            healthImage.rectTransform.sizeDelta = new Vector2(50f, 50f);
            healthImage.texture = HealthDefault;

            sprites.Add(healthImage);
        }
    }

    public void UpdateHealth(int currHealth)
    {
        for (int i = 1; i < sprites.Count; i++)
        {
            if (i < currHealth)
            {
                sprites[i].texture = HealthDefault;
            }

            else
            {
                sprites[i].texture = HealthDamaged;
            }
        }
    }


}
