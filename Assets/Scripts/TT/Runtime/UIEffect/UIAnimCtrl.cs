using System;

public class UIAnimCtrl
{
    int _maxCount, _curCount;

    UIAnim[] _anims;

    Action _callbackOnDone;

    public UIAnimCtrl(UIAnim[] anims)
    {
        this._anims = anims;
        _maxCount = anims.Length;
        _curCount = 0;
    }

    public void PlayIntro(Action callOnDone)
    {
        _callbackOnDone = callOnDone;
        if (_anims.Length == 0) _callbackOnDone?.Invoke();
        _curCount = 0;
        for (int i = 0; i < _anims.Length; i++)
        {
            _anims[i].ShowIntro(OnDone);
        }
    }

    public void PlayOuttro(Action callOnDone)
    {
        _callbackOnDone = callOnDone;
        _curCount = 0;
        if (_anims.Length == 0) _callbackOnDone?.Invoke();
        for (int i = 0; i < _anims.Length; i++)
        {
            _anims[i].ShowOuttro(OnDone);
        }
    }

    void OnDone()
    {
        _curCount++;
        if (_curCount >= _maxCount) _callbackOnDone?.Invoke();
    }
}
