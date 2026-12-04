
using UnityEngine;
using DG.Tweening;

public class PanelTween : MonoBehaviour
{
    public RectTransform panel;

    public Vector2 hiddenPosition;
    public Vector2 shownPosition;

    public float duration = 0.5f;

    public void OpenPanel()
    {
        panel.DOKill();
        panel.gameObject.SetActive(true);

        panel.DOAnchorPos(shownPosition, duration)
            .SetEase(Ease.OutBack);
    }

    public void ClosePanel()
    {
        panel.DOKill();

        panel.DOAnchorPos(hiddenPosition, duration)
            .SetEase(Ease.InBack)
            .OnComplete(() => panel.gameObject.SetActive(false));
    }
}
