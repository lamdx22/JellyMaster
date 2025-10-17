using AYellowpaper.SerializedCollections;
using System;
using UnityEngine;
using UnityEngine.UI;

public enum SpecialPopupType
{
    UnlockSpermarket,
    UnlockPartimeJob,
    SpecialDish,
    SpecialLevel
}

public class SpecialPopup : Popup
{
    [SerializeField][SerializedDictionary] SerializedDictionary<SpecialPopupType, GameObject> _titles;
    [SerializeField][SerializedDictionary] SerializedDictionary<SpecialPopupType, GameObject> _icons;
    [SerializeField][SerializedDictionary] SerializedDictionary<SpecialPopupType, Button> _acceptBtns;
    [SerializeField][SerializedDictionary] SerializedDictionary<SpecialPopupType, Button> _skipBtns;

    Action<bool> _result;

    protected override void Awake()
    {
        base.Awake();

        foreach (var acceptBtn in _acceptBtns)
        {
            acceptBtn.Value.onClick.AddListener(() =>
            {
                this.HidePopup(() =>
                {
                    _result?.Invoke(true);
                    _result = null;
                });
            });
        }
        foreach (var skipBtn in _skipBtns)
        {
            skipBtn.Value.onClick.AddListener(() =>
            {
                this.HidePopup(() =>
                {
                    _result?.Invoke(false);
                    _result = null;
                });
            });
        }
    }

    public void ShowSpecialPopup(SpecialPopupType typePopup, Action<bool> result)
    {
        this._result = result;

        foreach (var obj in _titles) obj.Value.SetActive(false);
        foreach (var obj in _icons) obj.Value.SetActive(false);
        foreach (var obj in _acceptBtns) obj.Value.gameObject.SetActive(false);
        foreach (var obj in _skipBtns) obj.Value.gameObject.SetActive(false);

        _titles[typePopup].SetActive(true);
        _icons[typePopup].SetActive(true);
        _acceptBtns[typePopup].gameObject.SetActive(true);
        _skipBtns[typePopup].gameObject.SetActive(true);

        this.ShowPopup();
    }
}
