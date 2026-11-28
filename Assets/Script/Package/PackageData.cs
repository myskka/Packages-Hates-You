using UnityEngine;

[CreateAssetMenu(fileName = "PackageData", menuName = "Scriptable Objects/PackageData")]
public class PackageData : ScriptableObject
{
    public int maxHealth = 4;
    private int currentHealth;

    public int jumpStrength = 5;
    public float rowdyDurations = 3.0f;
    public float rowdyChance = 0.6f;
    void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        {
            Debug.Log("package hit");
        }

        if (currentHealth <= 0)
        {
            Debug.Log("package dead");
        }
    }
}
