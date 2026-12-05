using UnityEngine;

public class Enemy_Function : MonoBehaviour
{
    private PackageHealth packageHealth;

    private void Awake()
    {
        // I couldn't assign the 'box' gameObject in the inspector because it was showing an unassigned thingy,
        // so i opted to this instead. lmk if there's a solution to this
        GameObject packageObject = GameObject.Find("box");

        packageHealth = packageObject.GetComponent<PackageHealth>();
    }

    private void OnTriggerEnter(Collider other)
    {
        HandlePlayerContact(other.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandlePlayerContact(collision.gameObject);
    }

    private void HandlePlayerContact(GameObject other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (packageHealth.currState != PackageHealth.PackageState.OFF) packageHealth.SetCurrentState(PackageHealth.PackageState.OFF);
        Destroy(gameObject);
    }
}
