using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    public GameObject to_follow;
    public Vector3 cam_offset;
    public float smooth_speed = 0.125f;
    private Vector3 velocity = Vector3.zero;
    public Vector3 startPosition;

    public void Start()
    {
        if (to_follow != null)
        {
            startPosition = to_follow.transform.position + cam_offset;
            transform.position = startPosition;
        }
    }

    public void LateUpdate()
    {

        if (to_follow != null)
        {
            Vector3 desired_position = to_follow.transform.position + cam_offset;

            Vector3 smoothed_position = Vector3.SmoothDamp(transform.position, desired_position, ref velocity, smooth_speed);
            transform.position = smoothed_position;
        }
    }
}
