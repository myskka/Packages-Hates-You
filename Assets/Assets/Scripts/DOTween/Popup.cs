
using UnityEngine;
using DG.Tweening;

public class Popup : MonoBehaviour
{
    public GameObject popupPanel;
    public float duration = 0.3f;

    private RectTransform panelTransform;

    void Start()
    {
        panelTransform = popupPanel.GetComponent<RectTransform>();

        popupPanel.SetActive(false);
    }

    public void OpenPopup()
    {
        popupPanel.SetActive(true);

        panelTransform.localScale = Vector3.zero;

        panelTransform.DOScale(Vector3.one, duration)
            .SetEase(Ease.OutBack);
    }

    public void ClosePopup()
    {
        panelTransform.DOScale(Vector3.zero, duration)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                popupPanel.SetActive(false);
            });
    }

    public void ConfirmExit()
    {
        Application.Quit();
    }
}
