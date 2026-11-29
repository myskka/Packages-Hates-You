using UnityEngine;

public class ArrowHead : MonoBehaviour
{
    public Transform packageTarget;

    void Update()
    {
        if (packageTarget == null) return;

        Vector3 direction = new Vector3(
            packageTarget.position.x - transform.position.x,
            packageTarget.position.y - transform.position.y,
            0f
        );

        if (direction != Vector3.zero)
        {
            transform.up = direction.normalized;
        }
    }

    public void show()
    {
        gameObject.SetActive(true);
    }

    public void hide()
    {
        gameObject.SetActive(false);
    }
}