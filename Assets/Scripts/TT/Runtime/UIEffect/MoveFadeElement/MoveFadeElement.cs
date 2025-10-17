using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFadeElement : MonoBehaviour, IIntro, IOuttro
{
    [Header("Intro")]
    [SerializeField] protected MoveFadeSO _moveFadeIntro;
    [SerializeField] protected LeanTweenType _introEase = LeanTweenType.easeOutBack;

    [Header("Outtro")]
    [SerializeField] protected MoveFadeSO _moveFadeOuttro;
    [SerializeField] protected LeanTweenType _outtroEase = LeanTweenType.easeInBack;

    public float IntroDuration => _moveFadeIntro.Duration;
    public float OuttroDuration => _moveFadeOuttro.Duration;

    [SerializeField][Range(0f, 1f)] protected float _transTime;

    List<Tuple<RectTransform, CanvasGroup>> _children = new List<Tuple<RectTransform, CanvasGroup>>();

    Coroutine _coroutine;
    bool _isLoaded = false;

    public void Intro()
    {
        this.ShowIntro(null);
    }

    public void Outtro()
    {
        this.ShowOuttro(null);
    }

    public virtual bool LoadReferences()
    {
        if (_isLoaded) return true;
        for (int i = 0; i < transform.childCount; ++i)
        {
            var child = transform.GetChild(i);
            var element = new Tuple<RectTransform, CanvasGroup>(child.GetComponent<RectTransform>(),
                child.GetComponent<CanvasGroup>());

            _children.Add(element);
        }

        _isLoaded = true;
        return true;
    }

    public void ShowIntro(Action callbackOnComplete)
    {
        LoadReferences();
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(MoveElements(_children, _moveFadeIntro, _introEase, callbackOnComplete));
    }

    public void ShowOuttro(Action callbackOnComplete)
    {
        LoadReferences();
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(MoveElements(_children, _moveFadeOuttro, _outtroEase, callbackOnComplete));
    }

    IEnumerator MoveElements(List<Tuple<RectTransform, CanvasGroup>> children, MoveFadeSO data, LeanTweenType ease, Action callbackOnComplete)
    {
        float duration = data.Duration;

        for (int i = 0; i < children.Count; ++i)
        {
            LeanTween.cancel(children[i].Item1);
            //children[i].Item2?.DOKill();

            Vector2 fromPos = children[i].Item1.anchoredPosition;
            if (data.UseX) fromPos.x = data.FromX;
            if (data.UseY) fromPos.y = data.FromY;
            children[i].Item1.anchoredPosition = fromPos;
        }

        for (int i = 0; i < children.Count; ++i)
        {
            //children[i].Item2?.DOFade(data.ToFade, duration).SetEase(ease);
            if (data.UseX || data.UseY)
            {
                var child = children[i].Item1;
                Vector2 toPos = child.anchoredPosition;
                if (data.UseX) toPos.x = data.ToX;
                if (data.UseY) toPos.y = data.ToY;
                LeanTween.value(gameObject, child.anchoredPosition, toPos, duration)
                    .setOnUpdate((Vector3 val) =>
                {
                    child.anchoredPosition = val;
                }).setEase(ease);
            }
            yield return new WaitForSeconds(data.Duration * _transTime);
        }

        LeanTween.delayedCall(data.Duration * (1f - _transTime), () => callbackOnComplete?.Invoke());
    }
}
