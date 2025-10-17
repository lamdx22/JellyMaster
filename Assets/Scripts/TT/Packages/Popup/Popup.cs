using System;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    public event Action onDone;

    [SerializeField] protected Button _hideBtn, _overlayBtn;
    [SerializeField] protected CanvasGroup _overlay;
    [SerializeField] protected UIAnim _popup;
    [SerializeField] protected AudioClip _popupSound;
    [SerializeField] protected LeanTweenType _fadeEase = LeanTweenType.easeOutExpo;

    public UIAnim PopupAnim
    {
        get
        {
            if (_popup == null)
            {
                var popupObj = transform.Find("Popup");
                if (popupObj == null) return null;

                _popup = popupObj.GetComponent<UIAnim>();
            }
            return _popup;
        }
    }

    public CanvasGroup Overlay
    {
        get
        {
            if (_overlay == null)
            {
                var overlayObj = transform.Find("Overlay");
                if (overlayObj == null) return null;

                _overlay = overlayObj.GetComponent<CanvasGroup>();
            }
            return _overlay;
        }
    }

    public Button HideBtn
    {
        get
        {
            if (_hideBtn == null)
            {
                var hideBtnObj = _popup.transform.Find("HideBtn");
                if (hideBtnObj == null) return null;

                if (hideBtnObj.TryGetComponent<Button>(out _hideBtn))
                {
                    _hideBtn.onClick.AddListener(() => HidePopup(null));
                }
            }

            return _hideBtn;
        }
    }

    public Button OverlayBtn
    {
        get
        {
            if (_overlayBtn == null)
            {
                if (Overlay == null) return null;


                if (Overlay.TryGetComponent<Button>(out _overlayBtn))
                {
                    _overlayBtn.onClick.AddListener(() => HidePopup(null));
                }
            }

            return _overlayBtn;
        }
    }

    protected virtual void Awake()
    {
        HideBtn?.onClick.AddListener(() => HidePopup(null));
        OverlayBtn?.onClick.AddListener(() => HidePopup(null));
    }

    [ContextMenu("LoadReferences")]
    protected virtual void LoadReferences()
    {
        if (PopupAnim == null) Debug.Log("Can't load: PopupAnim");
        if (Overlay == null) Debug.Log("Can't load: Overlay");
        if (HideBtn == null) Debug.Log("Can't load: HideBtn");
        if (OverlayBtn == null) Debug.Log("Can't load: OverlayBtn");
    }

    public virtual void ShowPopup(Action callbackOnComplete = null)
    {
        SetInteracableHideButton(false);
        gameObject.SetActive(true);
        if (_overlay != null)
            _overlay?.LeanAlpha(1f, _popup.Intro.IntroDuration)
                .setEase(_fadeEase);
        _popup.ShowIntro(() =>
        {
            SetInteracableHideButton(true);
            callbackOnComplete?.Invoke();
        });

        if (_popupSound != null) { AudioManager.Instance.PlaySoundEffect(_popupSound); }
    }

    public virtual void HidePopup(Action callbackOnComplete = null)
    {
        SetInteracableHideButton(false);
        if (_overlay != null)
            _overlay?.LeanAlpha(0f, _popup.Outtro.OuttroDuration)
                .setEase(_fadeEase);
        _popup.ShowOuttro(() =>
        {
            SetInteracableHideButton(true);
            callbackOnComplete?.Invoke();
            gameObject.SetActive(false);
        });

        onDone?.Invoke();
        onDone = null;
    }

    protected virtual void SetInteracableHideButton(bool active)
    {
        if (_hideBtn != null) _hideBtn.interactable = active;
        if (_overlayBtn != null) _overlayBtn.interactable = active;
    }
}
