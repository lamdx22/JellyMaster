using System;
using UnityEngine;

public class TransitionPanel : MonoBehaviour
{
    [SerializeField] CanvasGroup _overlay;
    [SerializeField] RectTransform _transition;
    [SerializeField] AudioClip _sound;
    [SerializeField] float _transitionTime;

    Vector2 _originTranPos;
    Vector2 _toTransPos;

    private void Awake()
    {
        _originTranPos = _transition.anchoredPosition;
        _toTransPos = -_transition.anchoredPosition;
    }

    private void OnDisable()
    {
        if (gameObject != null) LeanTween.cancel(gameObject);
        if (_overlay != null) LeanTween.cancel(_overlay.gameObject);
    }

    public void Transition(Action callOnSwap, Action callOnCompleted)
    {
        gameObject.SetActive(true);
        AudioManager.Instance.PlaySoundEffect(_sound);
        _overlay.alpha = 0f;
        _overlay.LeanAlpha(1f, _transitionTime / 2f).setOnComplete(() =>
        {
            callOnSwap?.Invoke();
            _overlay.LeanAlpha(0, _transitionTime / 2f).setOnComplete(() =>
            {
                callOnCompleted?.Invoke();
                gameObject.SetActive(false);
            });
        });

        _transition.anchoredPosition = _originTranPos;
        LeanTween.value(gameObject, _originTranPos, _toTransPos, _transitionTime)
            .setOnUpdate((Vector2 val) =>
        {
            _transition.anchoredPosition = val;
        });
    }
}
