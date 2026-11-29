using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    private Vector3 defaultPos;
    private float defaultFov;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float zoomFov = 40;
    private bool zoomed = false;
    Camera mainCamera;

    public void Awake()
    {
        defaultPos = transform.position;

        mainCamera = GetComponent<Camera>();
        defaultFov = mainCamera.fieldOfView;
    }
    private void Update()
    {
        Vector3 zoomedPos = new Vector3(playerTransform.position.x, playerTransform.position.y, defaultPos.z);
        Vector3 targetPos = zoomed ? zoomedPos : defaultPos;
        float targetFov = zoomed ? zoomFov : defaultFov;

        transform.position = Vector3.Lerp(transform.position, targetPos, 6 * Time.deltaTime);
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFov, 6 * Time.deltaTime);
    }

    public void  ZoomInToPlayer()
    {
        zoomed = true;
    }

    public void ReturnToDefaultPos()
    {
        zoomed = false;
    }
}
