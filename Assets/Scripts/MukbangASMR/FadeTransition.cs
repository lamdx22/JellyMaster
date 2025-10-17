using System;
using UnityEngine;

public class FadeTransition : MonoBehaviour
{
    [SerializeField] CanvasGroup _canvasGroup;
    [SerializeField] float _transitionTime = 1.5f;

    public void Transition(Action callOnSwap)
    {
        gameObject.SetActive(true);
        _canvasGroup.alpha = 0f;
        _canvasGroup.LeanAlpha(1f, _transitionTime / 2f).setOnComplete(() =>
        {
            callOnSwap?.Invoke();
            _canvasGroup.LeanAlpha(0, _transitionTime / 2f).setOnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        });
    }
}
