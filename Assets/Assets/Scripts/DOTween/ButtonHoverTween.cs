
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonHoverTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float scaleAmount = 1.1f;
    public float duration = 0.2f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(scaleAmount, duration);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(1f, duration);
    }
}
