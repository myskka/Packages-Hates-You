using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PackageHealth : MonoBehaviour
{
    public enum PackageState
    {
        ON,
        ROWDY,
        OFF
    }

    [SerializeField] private PackageData package;
    [SerializeField] private Transform packagePosition;
    [SerializeField] private Transform playerPosition;
    public Vector3 PostionOffset = new Vector3(-8, 0, 0);
    public int CurrentHealth { get; private set; }

    public Transform center;
    [SerializeField] private float maxOffsetX = 10f;
    [SerializeField] private GameObject QTE_Sprite;

    private float jumpMultiplier = 1f;
    public PackageState currState = PackageState.ON;
    private Rigidbody body;
    private Collider coll;

    private Coroutine collCoroutine;

    public bool is_playing = false;
    public float time_left = 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        coll = GetComponent<Collider>();

        if (GameManager.Instance != null && GameManager.Instance.package != null) package = GameManager.Instance.package;

        packagePosition = transform;
        SetCurrentState(currState);
        CurrentHealth = package.maxHealth;
    }

    public void SetCurrentState(PackageState state)
    {
        switch (state)
        {
            case PackageState.ON:
                QTE_Sprite.SetActive(false);

                body.isKinematic = true;
                StartRowdyTimer(package.rowdyDurations);
                StayWithPlayer();

                coll.enabled = false;
                break;

            case PackageState.ROWDY:
                QTE_Sprite.SetActive(true);

                body.isKinematic = true;
                StartRowdyTimer(package.rowdyDurations);
                StayWithPlayer();

                coll.enabled = false;
                break;

            case PackageState.OFF:
                QTE_Sprite.SetActive(false);

                body.isKinematic = false;
                coll.enabled = true;
                is_playing = false;

                if (currState != state)
                    PackageJump(package.jumpStrength);

                Debug.Log($"Package State: {currState} | PACKAGE OFF");
                break;
        }

        currState = state;
    }

    private void LimitX()
    {
        if (body == null) return;

        float centerX = center != null ? center.position.x : 0f;
        float minBoundX = centerX - maxOffsetX;
        float maxBoundX = centerX + maxOffsetX;
        float clampedX = Mathf.Clamp(body.position.x, minBoundX, maxBoundX);

        if (!Mathf.Approximately(body.position.x, clampedX))
        {
            body.position = new Vector3(clampedX, body.position.y, body.position.z);

            if (!body.isKinematic)
            {
                body.linearVelocity = new Vector3(0f, body.linearVelocity.y, body.linearVelocity.z);
            }
        }
    }

    public void FixedUpdate()
    {
        if (currState == PackageState.ON || currState == PackageState.ROWDY)
        {
            StayWithPlayer();
        }

        if (!body.isKinematic)
        {
            body.AddForce(Physics.gravity * package.gravityScale, ForceMode.Acceleration);
        }

        LimitX();
    }

    public void Update()
    {
        if (currState == PackageState.ON || currState == PackageState.ROWDY)
        {
            RowdyTimer();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform == playerPosition || collision.gameObject.CompareTag("Player"))
        {
            SetCurrentState(PackageState.ON);
            jumpMultiplier = 1f;
            return;
        }
        TakeDamage(1);
        SetCurrentState(PackageState.ON);

        jumpMultiplier = Mathf.Clamp(jumpMultiplier - 0.25f, 0.1f, 1f);

        PackageJump(package.jumpStrength * jumpMultiplier);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        GameManager.Instance.UpdateHealth(CurrentHealth);

        if (CurrentHealth <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }

    public void disableCollision(float dur)
    {
        if (collCoroutine != null)
        {
            StopCoroutine(collCoroutine);
        }

        collCoroutine = StartCoroutine(disableCollisionRoutine(dur));
    }

    private IEnumerator disableCollisionRoutine(float dur)
    {
        coll.enabled = false;
        yield return new WaitForSeconds(dur);
        coll.enabled = true;
        collCoroutine = null;
    }

    public void StartRowdyTimer(float duration)
    {
        is_playing = true;
        time_left = duration;
    }

    public void RowdyTimer()
    {
        if (!is_playing) return;

        if (time_left > 0f)
        {
            time_left -= Time.deltaTime;
            Debug.Log($"Package State: {currState} | Time Left: {time_left:F2}");
        }
        else
        {
            time_left = 0;
            is_playing = false;

            switch (currState)
            {
                case PackageState.ON:
                    SetCurrentState(PackageState.ROWDY);
                    break;

                case PackageState.ROWDY:
                    SetCurrentState(PackageState.OFF);
                    break;
            }
        }
    }

    public void PackageJump(float multiplier)
    {
        disableCollision(0.5f);

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        Vector3 awayDir = (Random.value > 0.5f) ? Vector3.right : Vector3.left;

        body.AddForce((Vector3.up * multiplier) + (awayDir * 2.5f), ForceMode.Impulse);
    }

    public void StayWithPlayer()
    {
        if (playerPosition != null)
            transform.position = playerPosition.position + PostionOffset;
    }

    private void OnDrawGizmosSelected()
    {
        float centerX = center != null ? center.position.x : 0f;
        float minBoundX = centerX - maxOffsetX;
        float maxBoundX = centerX + maxOffsetX;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            new Vector3(minBoundX, transform.position.y - 5f, transform.position.z),
            new Vector3(minBoundX, transform.position.y + 5f, transform.position.z)
        );
        Gizmos.DrawLine(
            new Vector3(maxBoundX, transform.position.y - 5f, transform.position.z),
            new Vector3(maxBoundX, transform.position.y + 5f, transform.position.z)
        );
    }
}