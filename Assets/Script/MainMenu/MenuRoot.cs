using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuRoot : MonoBehaviour
{
    public GameObject[] menuHuds;

    [Header("Menu Scripts")]
    public MainMenuScript mm;
    public LevelSelectScript ls;
    public StartUpScript su;
    public void HideAllMenus()
    {

    }
}
