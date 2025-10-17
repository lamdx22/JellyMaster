using UnityEngine;
using UnityEngine.UI;

public class RandBonusBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Image _sliderBar;
    [SerializeField] Image _point;
    [SerializeField] RectTransform[] _bonusRects;

    [Header("Informations")]
    [SerializeField] float _offset;
    [SerializeField] float[] _bonuses;
    [SerializeField] LeanTweenType _pointEaseType;
    [SerializeField] float _moveTime;

    [SerializeField] float _timeScaleBonus = 0.2f;
    [SerializeField] float _toScaleBonus = 1.4f;
    [SerializeField] LeanTweenType _bonusEaseType;

    float _runRange;
    int _tweenId;

    private void Awake()
    {
        _runRange = (_sliderBar.rectTransform.sizeDelta.x / 2f) - _offset;
        RunPoint();
    }

    int _curIndex;
    private void Update()
    {
        int index = GetCurrentIndex();
        if (index != _curIndex)
        {
            _curIndex = index;
            var seq = LeanTween.sequence();
            seq.append(LeanTween.scale(_bonusRects[_curIndex], Vector3.one * _toScaleBonus, _timeScaleBonus).setEase(_bonusEaseType));
            seq.append(LeanTween.scale(_bonusRects[_curIndex], Vector3.one, _timeScaleBonus).setEase(_bonusEaseType));
        }
    }

    public void RunPoint()
    {
        // reset point position
        LeanTween.cancel(_tweenId);
        Vector2 startPosition = new Vector2(-_sliderBar.rectTransform.rect.width / 2, _point.rectTransform.anchoredPosition.y);
        _point.rectTransform.anchoredPosition = startPosition;
        MoveRight();
    }

    void MoveRight()
    {
        Vector3 curPos = _point.rectTransform.anchoredPosition;
        _tweenId = LeanTween.value(_point.gameObject, curPos.x, _runRange, _moveTime).setOnUpdate((float val) =>
        {
            Vector2 newPos = _point.rectTransform.anchoredPosition;
            newPos.x = val;
            _point.rectTransform.anchoredPosition = newPos;
        }).setEase(_pointEaseType)
        .setOnComplete(() =>
        {
            MoveLeft();
        }).id;
    }

    void MoveLeft()
    {
        Vector3 curPos = _point.rectTransform.anchoredPosition;
        _tweenId = LeanTween.value(_point.gameObject, curPos.x, -_runRange, _moveTime).setOnUpdate((float val) =>
        {
            Vector2 newPos = _point.rectTransform.anchoredPosition;
            newPos.x = val;
            _point.rectTransform.anchoredPosition = newPos;
        }).setEase(_pointEaseType)
        .setOnComplete(() =>
        {
            MoveRight();
        }).id;
    }

    public void StopPoint()
    {
        LeanTween.cancel(_point.gameObject);
    }

    public float GetCurrentBonus()
    {
        _runRange = (_sliderBar.rectTransform.sizeDelta.x / 2f) - _offset;
        float wPerRange = (_runRange * 2f) / (float)_bonuses.Length;
        float curX = _point.rectTransform.anchoredPosition.x;

        float val = 0;
        if (curX < 0) val = _runRange - Mathf.Abs(curX);
        else val = curX + _runRange;

        int index = (int)(val / wPerRange);
        index = Mathf.Min(index, _bonuses.Length - 1);
        return _bonuses[index];
    }

    int GetCurrentIndex()
    {
        _runRange = (_sliderBar.rectTransform.sizeDelta.x / 2f) - _offset;
        float wPerRange = (_runRange * 2f) / (float)_bonuses.Length;
        float curX = _point.rectTransform.anchoredPosition.x;

        float val = 0;
        if (curX < 0) val = _runRange - Mathf.Abs(curX);
        else val = curX + _runRange;

        int index = (int)(val / wPerRange);
        return Mathf.Min(index, _bonuses.Length - 1);
    }
}
