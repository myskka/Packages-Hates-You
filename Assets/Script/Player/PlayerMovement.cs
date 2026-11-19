using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public int scrollSpeed = 8;
    void Update()
    {
        MoveForward();
        detect_floor();
    }

    void MoveForward()
    {
        transform.Translate(Vector3.right * scrollSpeed * Time.deltaTime);
    }

    void detect_floor()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 1f))
        {
            Levels level = hit.collider.GetComponent<Levels>();
            if (level != null)
            {
                level.SpawnOnContact();
            }
        }
    }
}
