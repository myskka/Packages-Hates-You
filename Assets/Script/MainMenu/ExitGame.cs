
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("EXIT BUTTON CLICKED!");

        Application.Quit();
    }
}
