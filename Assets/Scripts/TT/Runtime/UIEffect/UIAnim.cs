using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class UIAnim : MonoBehaviour
{
    [Header("Informations")]
    [SerializeField] protected bool _playOnEnable = true;
    [SerializeField] protected bool _blockButtonOnPlay = true;

    [SerializeField] protected List<Button> _buttons = new List<Button>();
    protected IIntro _intro;
    protected IOuttro _outtro;

    public IIntro Intro
    {
        get
        {
            if (_intro == null) _intro = GetComponent<IIntro>();
            return _intro;
        }
    }

    public IOuttro Outtro
    {
        get
        {
            if (_outtro == null) _outtro = GetComponent<IOuttro>();
            return _outtro;
        }
    }

    protected virtual void Awake()
    {
        LoadReferences();
    }

    protected virtual void OnEnable()
    {
        if (!_playOnEnable) return;

        this.ShowIntro(null);
    }

    public virtual bool LoadReferences()
    {
        // Find Intro and Outtro
        _intro = GetComponent<IIntro>();
        _outtro = GetComponent<IOuttro>();

        // Find all buttons
        _buttons = GetComponentsInChildren<Button>(true).ToList();

        return true;
    }

    public virtual void ShowIntro(Action callbackOnComplete)
    {
        if (_intro == null)
        {
            callbackOnComplete?.Invoke();
            return;
        }
        if (_blockButtonOnPlay) _buttons?.ForEach(btn => btn.interactable = false);
        if (!gameObject.activeSelf) gameObject.SetActive(true);
        _intro?.ShowIntro(() =>
        {
            callbackOnComplete?.Invoke();
            OnIntroComplete();
        });
    }

    public virtual void ShowOuttro(Action callbackOnComplete)
    {
        if (_outtro == null)
        {
            callbackOnComplete?.Invoke();
            return;
        }
        if (_blockButtonOnPlay) _buttons?.ForEach(btn => btn.interactable = false);
        _outtro?.ShowOuttro(() =>
        {
            callbackOnComplete?.Invoke();
            OnOuttroComplete();
        });
    }

    protected virtual void OnIntroComplete()
    {
        if (_blockButtonOnPlay) _buttons?.ForEach(btn => btn.interactable = true);
    }

    protected virtual void OnOuttroComplete()
    {
        if (_blockButtonOnPlay) _buttons?.ForEach(btn => btn.interactable = true);
    }
}
