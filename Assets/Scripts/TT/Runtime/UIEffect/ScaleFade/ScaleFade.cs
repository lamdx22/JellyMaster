using System;
using UnityEngine;

public class ScaleFade : MonoBehaviour, IIntro, IOuttro
{
    [Header("Intro")]
    [SerializeField] protected ScaleFadeSO _scaleFadeIntro;
    [SerializeField] protected LeanTweenType _introEase = LeanTweenType.easeOutBack;
    [Header("Outtro")]
    [SerializeField] protected ScaleFadeSO _scaleFadeOuttro;
    [SerializeField] protected LeanTweenType _outtroEase = LeanTweenType.easeInBack;
    protected CanvasGroup _canvasGroup = null;
    public float IntroDuration => _scaleFadeIntro.Duration;
    public float OuttroDuration => _scaleFadeOuttro.Duration;

    public virtual bool LoadReferences()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        return true;
    }

    public void ShowIntro(Action callbackOnComplete)
    {
        LoadReferences();
        Play(_scaleFadeIntro, _introEase, callbackOnComplete);
    }

    public void ShowOuttro(Action callbackOnComplete)
    {
        LoadReferences();
        Play(_scaleFadeOuttro, _outtroEase, callbackOnComplete);
    }

    protected void Play(ScaleFadeSO data, LeanTweenType ease, Action callbackOnComplete)
    {
        // Reset values
        LeanTween.cancel(gameObject);
        LeanTween.cancel(_canvasGroup.gameObject);

        transform.localScale = data.FromScale;
        float duration = data.Duration;

        // Play animations
        _canvasGroup.LeanAlpha(data.ToFade, duration).setEase(ease);
        transform.LeanScale(data.ToScale, duration).setEase(ease);

        LeanTween.delayedCall(duration, () => callbackOnComplete?.Invoke());
    }
}
