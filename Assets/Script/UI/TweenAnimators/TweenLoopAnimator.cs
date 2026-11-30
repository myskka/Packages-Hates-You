using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class TweenLoop2D : MonoBehaviour
{
    [SerializeField] private float playbackSpeed = 1f;
    [SerializeField] private float playbackDuration = 1f;
    [SerializeField] private int loopCount = -1;

    [Header("Animation Configurations")]
    [SerializeField] private Ease ease = Ease.OutBack;
    [SerializeField] private LoopType loop = LoopType.Yoyo;

    [Header("Target Tween")]
    [SerializeField] private Vector2 targetPosition = Vector2.one;
    [SerializeField] private Vector2 targetScale = Vector2.one;
    [SerializeField] private Vector2 targetRotation;


    private Tween currTween;
    private Vector2 defaultScale;
    private Vector2 defaultPosition;
    private Vector2 defaultRotation;

    private void Awake()
    {
        defaultScale = transform.localScale;
        defaultPosition = transform.position;
        defaultRotation = transform.eulerAngles;
    }

    private void OnDisable()
    {
        DisableTween();
    }
    private void OnDestroy()
    {
        currTween?.Kill();
    }

    public void PlayLoopTween()
    {
        currTween?.Kill();

        transform.position = new Vector3(defaultPosition.x, defaultPosition.y, transform.position.z);
        transform.localScale = new Vector3(defaultScale.x, defaultScale.y, transform.localScale.z);
        transform.eulerAngles = defaultRotation;

        Vector3 toPos = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
        Vector3 toScale = new Vector3(targetScale.x, targetScale.y, transform.localScale.z);

        currTween = DOTween.Sequence()
            .Join(transform.DOMove(toPos, playbackDuration).SetSpeedBased(true))
            .Join(transform.DOScale(toScale, playbackDuration).SetSpeedBased(true))
            .Join(transform.DORotate(targetRotation, 1f, RotateMode.FastBeyond360).SetSpeedBased(true))
            .SetEase(ease)
            .SetLoops(loopCount, loop)
            .OnUpdate(() =>
            {
                if (currTween != null && currTween.IsActive())
                {
                    currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
                }
            });

        currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
    }

    private void DisableTween()
    {
        currTween?.Kill();
        currTween = null;
        transform.localScale = defaultScale;
        transform.position = defaultPosition;
        transform.eulerAngles = defaultRotation;
    }
}
