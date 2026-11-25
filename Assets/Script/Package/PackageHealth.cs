using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PackageHealth : MonoBehaviour
{
    [SerializeField] private PackageData healthData;
    [SerializeField] private float damageJumpForce = 0.25f;

    public int CurrentHealth { get; private set; }

    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        CurrentHealth = healthData.maxHealth;
    }

    // this calls the damage thingy when it touches the floor.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
            TakeDamage(1);
    }

    public void TakeDamage(int amount)
    {
    // just to check if the package is taking damage.
        Debug.Log($"{gameObject.name} damaged!");

        if (amount <= 0 || CurrentHealth <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        body.AddForce(Vector3.up * damageJumpForce, ForceMode.Impulse);

        if (CurrentHealth == 0)
            Debug.Log($"{gameObject.name} dead!");
    }
}
