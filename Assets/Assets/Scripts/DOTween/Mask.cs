
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class Mask : MonoBehaviour
{
    public GameObject transitionMask;
    public RectTransform circle;

    void Start()
    {
        transitionMask.SetActive(false);
    }

    public void StartGame()
    {
        transitionMask.SetActive(true);

        circle.localScale = Vector3.zero;

        circle.DOScale(1f, 0.7f)
            .SetEase(Ease.InOutCubic)
            .OnComplete(() =>
            {
                SceneManager.LoadScene("GameScene");
            });
    }
}
