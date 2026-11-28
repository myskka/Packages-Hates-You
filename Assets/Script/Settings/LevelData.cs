using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] private PackageData package;
    public GameObject[] levelPlatformsPrefab;
    public float roadMaxProgress = 100f;
    public int roadSpeed = 6;
}
