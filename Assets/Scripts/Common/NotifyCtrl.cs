using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotifyCtrl : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _message;
    [SerializeField] CanvasGroup _canvasGroup;
    [SerializeField] float _timeMove;
    [SerializeField] LeanTweenType _ease;
    [SerializeField] Vector2 _toPos;
    Vector2 _originPos;

    RectTransform _rectTransform;
    ContentSizeFitter _contentSizeFitter;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _contentSizeFitter = GetComponent<ContentSizeFitter>();
        _originPos = _rectTransform.anchoredPosition;
    }

    public void Show(string message)
    {
        gameObject.SetActive(true);
        LeanTween.cancel(gameObject);
        _message.text = message;
        _canvasGroup.LeanAlpha(1f, _timeMove).setEase(LeanTweenType.easeOutQuint);
        LeanTween.value(gameObject, _originPos, _originPos + _toPos, _timeMove)
            .setEase(_ease)
            .setOnUpdate((Vector2 val) =>
            {
                _rectTransform.anchoredPosition = val;
            })
            .setOnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }
}
