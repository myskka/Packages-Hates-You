using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.ShaderData;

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

    [SerializeField] private Camera mainCam;
    [SerializeField] private float screenPadding = 0.05f;
    [SerializeField] private GameObject QTE_Sprite;
    float jumpMultiplier = 1f;
    public PackageState currState = PackageState.ON;
    private Rigidbody body;
    private Collider coll;

    private Coroutine collCoroutine;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        coll = GetComponent<Collider>();

        package = GameManager.Instance.package;

        packagePosition = transform;

        SetCurrentState(currState);

        CurrentHealth = package.maxHealth;
    }

    public void SetCurrentState(PackageState state)
    {
        currState = state;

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

                PackageJump(package.jumpStrength);

                Debug.Log($"Package State: {currState} | PACKAGE OFF");

                break;
        }
    }

    private void LimitToCamera()
    {
        if (mainCam == null) return;

        
        Vector3 viewPos = mainCam.WorldToViewportPoint(body.position);
        float clampedX = Mathf.Clamp(viewPos.x, screenPadding, 1f - screenPadding);

        if (!Mathf.Approximately(viewPos.x, clampedX))
        {
            viewPos.x = clampedX;
            Vector3 clampedWorldPos = mainCam.ViewportToWorldPoint(viewPos);

            clampedWorldPos.y = body.position.y;
            clampedWorldPos.z = body.position.z;

            body.position = clampedWorldPos;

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

        LimitToCamera();

        body.AddForce(Physics.gravity * package.gravityScale, ForceMode.Acceleration);
    }

    public void Update()
    {
        if (currState == PackageState.ON || currState == PackageState.ROWDY)
        {
            RowdyTimer();
        }
    }
    // this calls the damage thingy when it touches the floor.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform == playerPosition|| collision.gameObject.CompareTag("Player"))
        {
            SetCurrentState(PackageState.ON);
            jumpMultiplier = 1f;
            return;
        }

        jumpMultiplier = Mathf.Clamp(jumpMultiplier - 0.25f, 0.1f, 1f);

        PackageJump((package.jumpStrength * jumpMultiplier));
        TakeDamage(1);
            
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

    public bool is_playing = false;
    public float time_left = 0f;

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
        float awayPos = transform.position.x - playerPosition.position.x;
        Vector3 awayDir = Vector3.left;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;

        awayDir = (Random.value > 0.5f) ? Vector3.right : Vector3.left;

        body.AddForce((Vector3.up * multiplier) + (awayDir * 2.5f), ForceMode.Impulse);
    }
    public void StayWithPlayer()
    {
        if (playerPosition != null) transform.position = playerPosition.position + PostionOffset;
    }
}
