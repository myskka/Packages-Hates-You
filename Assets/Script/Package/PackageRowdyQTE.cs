using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageRowdyQTE : MonoBehaviour
{
    public PackageData package;
    public PackageHealth packageState;

    public Slider QTE_Progress;
    public CanvasGroup QTE_Hud;
    public RawImage QTE_BUTTON_Image;
    public Texture leftButton;
    public Texture rightButton;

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

        ButtonUI();
    }
    public Vector2 DefaultSize = new Vector2(50f, 50f);
    public void ButtonUI()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            QTE_BUTTON_Image.rectTransform.sizeDelta = DefaultSize * 0.8f;
        else if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow))
            QTE_BUTTON_Image.rectTransform.sizeDelta = DefaultSize;

        if (flipped) QTE_BUTTON_Image.texture = leftButton;
        else QTE_BUTTON_Image.texture = rightButton;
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
                flipped = !flipped;
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) 
            { 
                currentRowdy += 5f;
                flipped = !flipped;
            }
        }
    }

    void DecreaseRowdyBySecond()
    {
        if (currentRowdy > 0f)
        {
            currentRowdy -= package.rowdyStrength * Time.deltaTime;
            currentRowdy = Mathf.Clamp(currentRowdy, 0f, maxRowdy);
        }
    }
}
