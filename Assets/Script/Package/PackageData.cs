using UnityEngine;

[CreateAssetMenu(fileName = "PackageData", menuName = "Scriptable Objects/PackageData")]
public class PackageData : ScriptableObject
{
    public int maxHealth = 4;
    private int currentHealth;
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
