using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageRowdyQTE : MonoBehaviour
{
    public PackageData package;
    public PackageHealth packageState;

    public Slider QTE_Progress;
    public CanvasGroup QTE_Hud;
    public TMP_Text QTE_BUTTON_text;

    float currentRowdy = 0.0f;
    float maxRowdy = 0.0f;
    bool flipped = false;

    void Start()
    {
        ResetRowdy();
        OutRowd();
    }

    public void ResetRowdy()
    {
        if (GameManager.Instance != null && GameManager.Instance.package != null)
        {
            package = GameManager.Instance.package;
            maxRowdy = package.rowdyHealth;
        }

        if (maxRowdy <= 0f)
        {
            maxRowdy = 100f;
        }

        QTE_Progress.maxValue = maxRowdy;
        currentRowdy = maxRowdy * 0.5f;
        QTE_Progress.value = currentRowdy;
    }

    public void InRowdy()
    {
        QTE_Hud.alpha = 1f;

        IncreaseRowdyProgress();
        DecreaseRowdyBySecond();

        QTE_Progress.value = currentRowdy;

        if (currentRowdy >= maxRowdy)
        {
            packageState.SetCurrentState(PackageHealth.PackageState.ON);
        }
        else if (currentRowdy <= 0f)
        {
            packageState.SetCurrentState(PackageHealth.PackageState.OFF);
        }

        if (flipped) QTE_BUTTON_text.text = "-->";
        else QTE_BUTTON_text.text = "<--";
    }

    public void OutRowd()
    {
        QTE_Hud.alpha = 0f;
    }

    void IncreaseRowdyProgress()
    {
        if (flipped)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) 
            { 
                currentRowdy += 5f;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) 
            { 
                currentRowdy += 5f;
            }
        }
    }

    void DecreaseRowdyBySecond()
    {
        if (currentRowdy > 0f)
        {
            currentRowdy -= 1f * Time.deltaTime;
            currentRowdy = Mathf.Clamp(currentRowdy, 0f, maxRowdy);
        }
    }
}
