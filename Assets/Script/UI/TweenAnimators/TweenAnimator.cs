using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

public class TweenAnimator : MonoBehaviour
{
    [SerializeField] private float playbackSpeed = 1f;
    [SerializeField] private float playbackDuration = 1f;
    [SerializeField] private Ease ease = Ease.OutBack;

    [Header("Target Tween")]
    [SerializeField] private Vector2 targetPosition = Vector2.one;
    [SerializeField] private Vector2 targetScale = Vector2.one;
    [SerializeField] private Vector2 targetRotation;

    [Header("Events")]
    public UnityEvent TweenCompleted;
    public event Action OnTweencompleted;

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

    private void OnDestroy()
    {
        currTween?.Kill();
    }

    public void PlayTween()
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
            .OnUpdate(() =>
            {
                if (currTween != null && currTween.IsActive())
                {
                    currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
                }
            }
            )
            .OnComplete(OnTweenIsFinished)
            ;

        currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
    }
    public void PlayBackwardTween()
    {
        currTween?.Kill();

        Vector3 startPos = new Vector3(targetPosition.x, targetPosition.y, transform.position.z);
        Vector3 startScale = new Vector3(targetScale.x, targetScale.y, transform.localScale.z);

        transform.position = startPos;
        transform.localScale = startScale;
        transform.eulerAngles = targetRotation;

        currTween = DOTween.Sequence()
            .Join(transform.DOMove(defaultPosition, playbackDuration).SetSpeedBased(true))
            .Join(transform.DOScale(defaultScale, playbackDuration).SetSpeedBased(true))
            .Join(transform.DORotate(targetRotation, 1f, RotateMode.FastBeyond360).SetSpeedBased(true))
            .SetEase(ease)
            .OnUpdate(() =>
            {
                if (currTween != null && currTween.IsActive())
                {
                    currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
                }
            }
            )
            .OnComplete(OnTweenIsFinished)
            ;

        currTween.timeScale = Mathf.Max(0.01f, playbackSpeed);
    }

    private void OnTweenIsFinished()
    {
        TweenCompleted?.Invoke();
        OnTweencompleted?.Invoke();
    }
}


