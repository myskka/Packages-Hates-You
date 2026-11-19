using System;
using System.Linq;
using UnityEngine;

public class Levels : MonoBehaviour
{
    public GameObject[] levelPlatformsPrefab;
    public PlatformsSystem platformsSystem;
    bool spawned = false;

    private void Awake()
    {
        if (platformsSystem == null)
        {
            platformsSystem = FindObjectOfType<PlatformsSystem>();
        }

    }
    public void SpawnOnContact()
    {
        if (!spawned)
        {
            SpawnLevelPlatform(UnityEngine.Random.Range(0, levelPlatformsPrefab.Length), new Vector3(transform.position.x - (-13), transform.position.y, transform.position.z));
            
            platformsSystem.currentPlatform = this.gameObject;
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
