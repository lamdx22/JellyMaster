using System.Collections;
using TMPro;
using UnityEngine;

[System.Serializable]
public class RangeValue
{
    public float MinVal, MaxVal;
}

public class VirtualViewerCtrl : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _viewerTxt;
    [SerializeField] RangeValue _defaultViewer, _timeChange, _changeRange;

    public int CurrentViewer => _currentViewer;

    int _currentViewer;
    Coroutine _coroutine;

    private void OnEnable()
    {
        _currentViewer = (int)GetRandomValue(_defaultViewer);
        _coroutine = StartCoroutine(ChangeViewer());
    }

    void OnDisable()
    {
        StopCoroutine(_coroutine);
    }

    IEnumerator ChangeViewer()
    {
        _currentViewer += (int)GetRandomValue(_changeRange);
        if (_currentViewer < 0) _currentViewer = 0;
        _viewerTxt.text = _currentViewer.ToString("#,##0");

        yield return new WaitForSeconds(GetRandomValue(_timeChange));
        _coroutine = StartCoroutine(ChangeViewer());
    }

    float GetRandomValue(RangeValue rangeValue)
    {
        return UnityEngine.Random.Range(rangeValue.MinVal, rangeValue.MaxVal);
    }
}
