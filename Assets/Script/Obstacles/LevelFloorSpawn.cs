using System;
using System.Linq;
using UnityEngine;

public class Levels : MonoBehaviour
{
    public GameObject[] levelPlatformsPrefab;
    public PlatformsSystem platformsSystem;
    [SerializeField] private float platformYAxisOffset = 0f;
    [SerializeField] private float platformXAxisOffset = 13f;
    [SerializeField] private LayerMask platformLayer;
    [SerializeField] private float raycastOriginYOffset = 1.2f;
    [SerializeField] private float raycastDistance = 5f;
    bool spawned = false;
    private int spawn_amount = 1;

    [Header("Timer")]
    private float SpawnTimer = 1.4f;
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
            spawned = true;
            is_playing = false;

            for (int i = 1; i <= spawn_amount; i++)
            {
                Vector3 targetPos = new Vector3(
                    transform.position.x + ((platformXAxisOffset + 2) * i),
                    transform.position.y + platformYAxisOffset,
                    transform.position.z
                );

                if (!HasPlatformAtPosition(targetPos))
                {
                    SpawnLevelPlatform(UnityEngine.Random.Range(0, levelPlatformsPrefab.Length), targetPos);
                }
            }

            if (platformsSystem != null)
            {
                platformsSystem.currentPlatform = this.gameObject;
            }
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

            Vector3 targetPos = new Vector3(
                transform.position.x + platformXAxisOffset,
                transform.position.y + platformYAxisOffset,
                transform.position.z
            );

            if (!HasPlatformAtPosition(targetPos))
            {
                SpawnLevelPlatform(UnityEngine.Random.Range(0, levelPlatformsPrefab.Length), targetPos);
            }
        }
    }

    private bool HasPlatformAtPosition(Vector3 targetPos)
    {
        Vector3 rayOrigin = new Vector3(
            targetPos.x + platformXAxisOffset,
            targetPos.y + raycastOriginYOffset,
            targetPos.z
        );

        Debug.DrawRay(rayOrigin, Vector3.down * raycastDistance, Color.yellow, 1f);

        if (platformLayer.value != 0)
        {
            return Physics.Raycast(rayOrigin, Vector3.down, raycastDistance, platformLayer);
        }

        return Physics.Raycast(rayOrigin, Vector3.down, raycastDistance);
    }

    public void SpawnLevelPlatform(int index, Vector3 position)
    {
        if (index < 0 || index >= levelPlatformsPrefab.Length) return;

        if (levelPlatformsPrefab[index] == null) return;

        //if (!platformsSystem.CanAddPlatforms()) return;

        GameObject platform = Instantiate(levelPlatformsPrefab[index], position, Quaternion.identity);
        Levels p = platform.GetComponent<Levels>();
        platform.transform.SetParent(platformsSystem.transform, true);
        p.levelPlatformsPrefab = GameManager.Instance.levelData.levelPlatformsPrefab;

        if (p != null)
        {
            p.platformsSystem = platformsSystem;
        }

        platformsSystem.AddPlatforms(platform);
    }
}