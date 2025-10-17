using System;
using UnityEngine;

public class MoveFade : MonoBehaviour, IIntro, IOuttro
{
    [Header("Intro")]
    [SerializeField] protected MoveFadeSO _moveFadeIntro;
    [SerializeField] protected LeanTweenType _introEase = LeanTweenType.easeOutBack;

    [Header("Outtro")]
    [SerializeField] protected MoveFadeSO _moveFadeOuttro;
    [SerializeField] protected LeanTweenType _outtroEase = LeanTweenType.easeInBack;

    public float IntroDuration => _moveFadeIntro.Duration;
    public float OuttroDuration => _moveFadeOuttro.Duration;

    protected CanvasGroup _canvasGroup = null;
    public virtual bool LoadReferences()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        return true;
    }

    public virtual void ShowIntro(Action callbackOnComplete)
    {
        LoadReferences();
        this.Play(_moveFadeIntro, _introEase, callbackOnComplete);
    }

    public virtual void ShowOuttro(Action callbackOnComplete)
    {
        LoadReferences();
        this.Play(_moveFadeOuttro, _outtroEase, callbackOnComplete);
    }

    protected virtual void Play(MoveFadeSO data, LeanTweenType ease, Action callbackOnComplete)
    {
        // Reset values
        LeanTween.cancel(gameObject);
        LeanTween.cancel(_canvasGroup.gameObject);

        RectTransform rectTran = GetComponent<RectTransform>();

        _canvasGroup.alpha = data.FromFade;
        float duration = data.Duration;

        Vector3 fromPos = rectTran.anchoredPosition;
        if (data.UseX) fromPos.x = data.FromX;
        if (data.UseY) fromPos.y = data.FromY;

        rectTran.anchoredPosition = fromPos;

        // Play animations
        _canvasGroup.LeanAlpha(data.ToFade, duration).setEase(ease);

        if (data.UseX || data.UseY)
        {
            Vector3 toPos = rectTran.anchoredPosition;
            if (data.UseX) toPos.x = data.ToX;
            if (data.UseY) toPos.y = data.ToY;
            transform.LeanMoveLocal(toPos, duration).setEase(ease);
            LeanTween.value(gameObject, fromPos, toPos, duration).setOnUpdate((Vector3 val) =>
            {
                rectTran.anchoredPosition = val;
            }).setEase(ease);
        }

        LeanTween.delayedCall(duration, () => callbackOnComplete?.Invoke());
    }
}
