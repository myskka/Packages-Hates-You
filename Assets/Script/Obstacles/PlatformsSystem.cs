using System.Collections.Generic;
using UnityEngine;

public class PlatformsSystem : MonoBehaviour
{
    private Queue<GameObject> platformsQueue = new Queue<GameObject>();

    [SerializeField] private List<GameObject> startingPlat;
    public GameObject currentPlatform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Camera mainCamera;
    float maxPlatformDistance = 25f;
    int minPlatforms = 4;
    public float platformsSpeed = 15f;

    public bool CanAddPlatforms()
    {
        return platformsQueue.Count < minPlatforms;
    }

    private void Start()
    {
        if (startingPlat == null) return;

        foreach (GameObject platform in startingPlat)
        {
            if (platform != null && !platformsQueue.Contains(platform))
            {
                platformsQueue.Enqueue(platform);
            }
        }
    }

    public void AddPlatforms(GameObject platform)
    {
        if (platform == null) return;
        if (platformsQueue.Contains(platform)) return;
        if (!CanAddPlatforms()) RemoveOldPlatform();

        platformsQueue.Enqueue(platform);
        RemoveOldPlatform();
    }

    public void RemoveOldPlatform()
    {
        while (platformsQueue.Count > 3)
        {
            GameObject oldestP = platformsQueue.Peek();

            if (oldestP == null)
            {
                platformsQueue.Dequeue();
                continue;
            }

            Renderer rend = oldestP.GetComponentInChildren<Renderer>();
            float rightEdgeX = rend != null ? rend.bounds.max.x : oldestP.transform.position.x;
            Vector3 viewportPos = mainCamera.WorldToViewportPoint(new Vector3(rightEdgeX, oldestP.transform.position.y, oldestP.transform.position.z));

            if (viewportPos.z < 0f || viewportPos.x < -0.1f)
            {
                platformsQueue.Dequeue();
                Destroy(oldestP);
            }
            else
            {
                break;
            }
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