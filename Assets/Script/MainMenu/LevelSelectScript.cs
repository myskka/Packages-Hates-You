using UnityEngine;

public class LevelSelectScript : MonoBehaviour
{
    public SceneChanger SC;
    
    public void ProceedToLevel()
    {
        SC.LoadScene("GameScene");
    }
}
