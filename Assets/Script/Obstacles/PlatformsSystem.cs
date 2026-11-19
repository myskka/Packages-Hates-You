using System.Collections.Generic;
using UnityEngine;

public class PlatformsSystem : MonoBehaviour
{
    private Queue<GameObject> platformsQueue = new Queue<GameObject>();

    [SerializeField] private List<GameObject> startingPlat;
    public GameObject currentPlatform;
    public float platformsSpeed = 15f;

    private void Start()
    {
        foreach (GameObject platform in startingPlat)
        {
            platformsQueue.Enqueue(platform);
        }
    }

    public void AddPlatforms(GameObject platform)
    {
        platformsQueue.Enqueue(platform);
        RemoveOldPlatform();
    }
    public void RemoveOldPlatform()
    {
        if (platformsQueue.Count > 3)
        {
            GameObject oldPlatform = platformsQueue.Dequeue();
            Destroy(oldPlatform);
        }
    }

    public void LateUpdate()
    {
        MoveBackwards();
    }

    public void MoveBackwards()
    {
        transform.Translate(Vector3.left * platformsSpeed * Time.deltaTime);
    }
}
