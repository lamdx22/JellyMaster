using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatInFrontCanvas : MonoBehaviour
{
    #region Static Method
    static LinkedList<FloatInFrontCanvas> _floatingList = new LinkedList<FloatInFrontCanvas>();

    public static void ReturnAll()
    {
        foreach (var f in _floatingList)
        {
            f.ReturnOrigin(true);
        }
    }
    #endregion

    Canvas _canvas;
    private int _originalSiblingIndex;

    Transform _parent;
    Action _callbackOnComplete;
    Coroutine _coroutine;

    int _countProcess = 0;

    private void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        _originalSiblingIndex = transform.GetSiblingIndex();
        _parent = transform.parent;
    }

    public void ShowInFrontForSeconds(float time, Action callbackOnComplete = null)
    {
        _callbackOnComplete = callbackOnComplete;
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(ShowInFrontCoroutine(time));
    }

    private IEnumerator ShowInFrontCoroutine(float time)
    {
        ShowInFront();
        yield return new WaitForSeconds(time);
        ReturnOrigin();
        _callbackOnComplete?.Invoke();
    }

    public void ShowInFront()
    {
        ++_countProcess;
        transform.SetParent(_canvas.transform);
        transform.SetAsLastSibling();
    }

    public void ReturnOrigin(bool immediate = false)
    {
        _countProcess = (immediate) ? (0) : (_countProcess - 1);
        if (_countProcess <= 0)
        {
            _countProcess = 0;
            transform.SetParent(_parent);
            transform.SetSiblingIndex(_originalSiblingIndex);
        }
    }
}
