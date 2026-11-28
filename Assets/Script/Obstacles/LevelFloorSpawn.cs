using System;
using System.Linq;
using UnityEngine;

public class Levels : MonoBehaviour
{
    public GameObject[] levelPlatformsPrefab;
    public PlatformsSystem platformsSystem;
    public float platformYAxisOffset = 0f;
    public float platformXAxisOffset = -13f;
    bool spawned = false;

    [Header("Timer")]
    public float SpawnTimer = 10.5f;
    float TimeLeft = 5.5f;
    private bool is_playing = false;

    public void Awake()
    {
        is_playing = true;
        TimeLeft = SpawnTimer;
    }

    public void SpawnOnContact()
    {
        if (!spawned)
        {
            SpawnLevelPlatform(UnityEngine.Random.Range(0, levelPlatformsPrefab.Length), 
                new Vector3(
                    transform.position.x - platformXAxisOffset, 
                    transform.position.y + platformYAxisOffset, 
                    transform.position.z
                   ));
            
            platformsSystem.currentPlatform = this.gameObject;
        }
    }

    public void Update()
    {
        TimedSpawn();
    }

    public void TimedSpawn()
    {
        if (!is_playing || spawned) return;

        if (TimeLeft > 0)
        {
            TimeLeft -= Time.deltaTime;
        }

        else
        {
            TimeLeft = 0;
            is_playing = false;

            SpawnLevelPlatform(UnityEngine.Random.Range(0, levelPlatformsPrefab.Length),
                new Vector3(
                    transform.position.x - platformXAxisOffset,
                    transform.position.y + platformYAxisOffset,
                    transform.position.z
                   ));
        }
    }

    public void SpawnLevelPlatform(int index, Vector3 position)
    {
        if (index < 0 || index >= levelPlatformsPrefab.Length)
        {
            Debug.LogError("Invalid level platform index: " + index);
            return;
        }

        GameObject platform = Instantiate(levelPlatformsPrefab[index], position, Quaternion.identity);
        Levels p = platform.GetComponent<Levels>();
        platform.transform.SetParent(platformsSystem.transform, true);

        p.platformsSystem = platformsSystem;
        p.platformsSystem.AddPlatforms(platform);

        spawned = true;
    }
}
