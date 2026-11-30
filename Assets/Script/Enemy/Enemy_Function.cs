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
        // the player needs to be tagged as "Player" for this to work (I set the PlayerCharacter tag to "Player")
        if (!other.CompareTag("Player"))
            return;

        packageHealth.SetCurrentState(PackageHealth.PackageState.OFF);
        // not sure if we want the obstacle to be destroyed on contact, but I put it here for now
        // fun note: what if we get destroyed a sprite of the obstacles on contact?
        Destroy(gameObject);
    }
}
