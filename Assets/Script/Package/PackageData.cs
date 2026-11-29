using UnityEngine;

[CreateAssetMenu(fileName = "PackageData", menuName = "Scriptable Objects/PackageData")]
public class PackageData : ScriptableObject
{
    public int maxHealth = 4;
    private int currentHealth;
    public float gravityScale = 1f;
    public int jumpStrength = 5;
    [Header("Rowdy")]
    public float rowdyHealth = 50f;
    public float rowdyStrength = 5f;
    public float rowdyDurations = 3.0f;
    public float rowdyChance = 0.6f;

    [Header("UI")]
    public Texture HealthDefault;
    public Texture HealthDamaged;
    void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        GameManager.Instance.UpdateHealth(currentHealth);

        {
            Debug.Log("package hit");
        }

        if (currentHealth <= 0)
        {
            Debug.Log("package dead");
        }
    }
}
