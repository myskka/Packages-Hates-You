using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    [Header("Player Configurations")]
    public int playerSpeed = 12;
    public int playerJumpHeight = 2;
    [SerializeField] private PlayerState playerState;
    [SerializeField] private PackageHealth packageState;

    [Header("Configurations")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckMargin = 0.1f;

    [SerializeField] private float screenPadding = 0.05f;
    [SerializeField] private Camera playerCam;
    private CameraBehaviour cameraBehaviour;
    private float moveX;
    [SerializeField] private BoxCollider playerCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cameraBehaviour = playerCam.GetComponent<CameraBehaviour>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        HandleVerticalMovement();

        if (packageState.currState == PackageHealth.PackageState.ROWDY)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (playerState.currState != PlayerState.states.ROWDY) 
                {
                    playerState.ChangePlayerState(PlayerState.states.ROWDY);
                    cameraBehaviour.ZoomInToPlayer();
                }
                else 
                { 
                    playerState.ChangePlayerState(PlayerState.states.RUN);
                    cameraBehaviour.ReturnToDefaultPos();
                }
            }
        }

        else cameraBehaviour.ReturnToDefaultPos();
    }

    void FixedUpdate()
    {
        HandlHorizontalMovement();
    }

    void detect_floor()
    {
        if (Physics.Raycast(transform.position, Vector3.down + new Vector3(0,0,1.0f), out RaycastHit hit, 500f))
        {
            Levels level = hit.collider.GetComponent<Levels>();
            OneWayBoxCollider oneWayPlatform = hit.collider.GetComponent<OneWayBoxCollider>();

            if (oneWayPlatform != null) oneWayPlatform.TryIgnoreCollision(GetComponent<Collider>());
        }
    }

    void HandleVerticalMovement()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            HandleJump();
        }
        else if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.UpArrow))
        {
            if (rb.linearVelocity.y > 0.01f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                rb.AddForce(Vector3.zero, ForceMode.Impulse);
            }
        }

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            HandleOneWayDown();
        }

        detect_floor();
    }
    void HandlHorizontalMovement()
    {
        Vector3 cRight = playerCam.transform.right;
        cRight.y = 0f;
        cRight.Normalize();

        rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

        moveX = Input.GetAxis("Horizontal");
        Vector3 worldTarget = rb.position + transform.right * moveX * playerSpeed * Time.fixedDeltaTime;

        Vector3 viewPos = playerCam.WorldToViewportPoint(worldTarget);
        viewPos.x = Mathf.Clamp(viewPos.x, screenPadding, 1f - screenPadding);

        Vector3 clampedPos = playerCam.ViewportToWorldPoint(viewPos);
        clampedPos.y = rb.position.y;

        rb.MovePosition(clampedPos);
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
                    rb.WakeUp();

                    rb.AddForce(Vector3.down, ForceMode.Impulse);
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
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * playerJumpHeight, ForceMode.Impulse);
        }
    }
}
