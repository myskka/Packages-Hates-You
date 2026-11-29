using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rigidbody;
    public int playerSpeed = 12;
    public int playerJumpHeight = 2;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckMargin = 0.1f;

    [SerializeField] private float screenPadding = 0.05f;
    [SerializeField] private Camera camera;
    private float moveX;
    [SerializeField] private BoxCollider playerCollider;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();

        rigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            HandleJump();
        }
        else if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow))
        {
            if (rigidbody.linearVelocity.y > 0.01f)
            {
                rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z);
                rigidbody.AddForce(Vector3.zero, ForceMode.Impulse);
            }
        }

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            HandleOneWayDown();
        }

        detect_floor();
    }
    void FixedUpdate()
    {
        HandleMovement();
    }

    void detect_floor()
    {
        if (Physics.Raycast(transform.position, Vector3.down + new Vector3(0,0,1.0f), out RaycastHit hit, 500f))
        {
            Levels level = hit.collider.GetComponent<Levels>();
            OneWayBoxCollider oneWayPlatform = hit.collider.GetComponent<OneWayBoxCollider>();

            if (oneWayPlatform != null)
            {
                oneWayPlatform.TryIgnoreCollision(GetComponent<Collider>());
                //oneWayPlatform.levels.SpawnOnContact();
            }

            if (level != null)
            {
                //level.SpawnOnContact();
            }
        }
    }
    void HandleMovement()
    {
        Vector3 cRight = camera.transform.right;
        cRight.y = 0f;
        cRight.Normalize();

        rigidbody.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

        moveX = Input.GetAxis("Horizontal");
        Vector3 worldTarget = rigidbody.position + transform.right * moveX * playerSpeed * Time.fixedDeltaTime;

        Vector3 viewPos = camera.WorldToViewportPoint(worldTarget);
        viewPos.x = Mathf.Clamp(viewPos.x, screenPadding, 1f - screenPadding);

        Vector3 clampedPos = camera.ViewportToWorldPoint(viewPos);
        clampedPos.y = rigidbody.position.y;

        rigidbody.MovePosition(clampedPos);
    }

    void HandleOneWayDown()
    {
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 250f, groundLayer))
            {
                OneWayBoxCollider oneWayPlatform = hit.collider.GetComponent<OneWayBoxCollider>();
                if (oneWayPlatform != null)
                {
                    oneWayPlatform.AllowDropThrough(playerCollider, 0.5f);
                    rigidbody.WakeUp();

                    rigidbody.AddForce(Vector3.down, ForceMode.Impulse);
                }
            }
        }   
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 endP = Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, 250f) ? hit.point : transform.position;

        Gizmos.DrawLine(transform.position, endP);
    }

    void HandleJump()
    {
        float rayDistance = playerCollider.bounds.extents.y + groundCheckMargin;
        if (Physics.Raycast(playerCollider.bounds.center, Vector3.down, out RaycastHit hit, rayDistance, groundLayer))
        {
            rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z);
            rigidbody.AddForce(Vector3.up * playerJumpHeight, ForceMode.Impulse);
        }
    }
}
