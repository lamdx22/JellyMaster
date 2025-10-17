using System;
using UnityEngine;

public class CoinAnim : MonoBehaviour
{
    [Header("Scale")]
    [SerializeField] float _timeScale = 0.3f;
    [SerializeField] Vector3 _toScale = Vector3.one;
    [SerializeField] LeanTweenType _easeScale = LeanTweenType.easeOutBack;
    [Header("Move")]
    [SerializeField] float _timeMove;
    [SerializeField] LeanTweenType _easeMove = LeanTweenType.easeInBack;

    RectTransform _rectTransform;
    RectTransform _parent;

    Vector2 _originPos;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _parent = transform.parent.GetComponent<RectTransform>();
        _originPos = _rectTransform.localPosition;
    }

    private void OnDisable()
    {
        if (gameObject != null)
        {
            LeanTween.cancel(gameObject);
        }
    }

    public void Spawn()
    {
        gameObject.SetActive(true);
        _rectTransform.localPosition = _originPos;
        transform.localScale = Vector3.zero;
        transform.LeanScale(_toScale, _timeScale)
            .setEase(_easeScale);
    }

    public void MoveToTarget(Vector2 toTarget, Action callbackOnDone)
    {
        LeanTween.value(gameObject, (Vector2)_rectTransform.position, toTarget, _timeMove)
        .setOnUpdate((Vector2 val) =>
        {
            _rectTransform.position = val;
        })
        .setOnComplete(() =>
        {
            callbackOnDone?.Invoke();
            transform.SetParent(_parent);
            _rectTransform.localPosition = _originPos;
            gameObject.SetActive(false);
        })
        .setEase(_easeMove);
    }
}
