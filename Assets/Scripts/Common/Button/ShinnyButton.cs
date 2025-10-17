using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShinnyButton : MonoBehaviour
{
    [SerializeField] Image _shinny;
    [SerializeField] bool _ignoreTimeScale = false;
    [Header("Scale")]
    [SerializeField] float _toScale = 1.2f;
    [SerializeField] float _fromScale = 1f;
    [SerializeField] float _timeScale = 0.7f;
    [SerializeField] LeanTweenType _scaleEase = LeanTweenType.easeInOutBack;
    [Header("Shinny")]
    [SerializeField] float _timeMove = 1.2f;
    [SerializeField] float _fromX = 500, _toX = -500;
    [SerializeField] LeanTweenType _moveEase = LeanTweenType.easeOutCubic;
    [Header("Time loop")]
    [SerializeField] float _minDelay = 1.5f;
    [SerializeField] float _maxDelay = 1.5f;

    Coroutine _coroutine;
    Button _btn;

    private void Awake()
    {
        _btn = GetComponent<Button>();
    }

    private void OnEnable()
    {
        transform.localScale = Vector3.one * _fromScale;

        StartCoroutine(WaitEndFrame(() =>
        {
            _coroutine = StartCoroutine(PlayEffect());
            _shinny.rectTransform.anchoredPosition = new Vector3(_fromX, 0);
        }));
    }

    private void OnDisable()
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
    }

    IEnumerator WaitEndFrame(Action callback)
    {
        yield return new WaitForEndOfFrame();
        callback?.Invoke();
    }

    IEnumerator PlayEffect()
    {
        if (_btn.interactable)
        {
            var seq = LeanTween.sequence();
            seq.append(gameObject.LeanScale(Vector3.one * _toScale, _timeScale).setEase(_scaleEase).setIgnoreTimeScale(_ignoreTimeScale));
            seq.append(LeanTween.value(_fromX, _toX, _timeMove).setEase(_moveEase).setOnUpdate((float posX) =>
            {
                _shinny.rectTransform.anchoredPosition = new Vector2(posX, 0);
            }).setIgnoreTimeScale(_ignoreTimeScale));
            seq.append(gameObject.LeanScale(Vector3.one * _fromScale, _timeScale).setEase(_scaleEase).setIgnoreTimeScale(_ignoreTimeScale));
        }
        if (_ignoreTimeScale)
        {
            yield return new WaitForSecondsRealtime(_timeMove + _timeScale * 2f + UnityEngine.Random.Range(_minDelay, _maxDelay));
        }
        else
        {
            yield return new WaitForSeconds(_timeMove + _timeScale * 2f + UnityEngine.Random.Range(_minDelay, _maxDelay));
        }
        _coroutine = StartCoroutine(PlayEffect());
    }
}
