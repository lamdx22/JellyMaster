using System;
using UnityEngine;
using UnityEngine.UI;

public class IngredientItem : MonoBehaviour
{
    public enum IngredientState { Lock, SwitchOptions, OnShelf, Hide, Idle, PourOut }

    public event Action<IngredientState> onChangeState;

    [SerializeField] protected Image _icon;
    [SerializeField] protected Transform _attachment;
    [SerializeField] PotCtrl _potCtrl;
    [SerializeField] Animator _anim;
    [SerializeField] RectTransform _fallPos;

    [field: SerializeField] public IngredientType Type { get; private set; }
    [SerializeField] protected IngredientState _state;

    public IngredientSO Info { get; protected set; }

    protected Transform _holder;
    protected Button _button;
    protected int _tweenId;
    protected float _curVolume;

    protected Button Btn
    {
        get
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
                _button.onClick.AddListener(() => OnTouch());
            }
            return _button;
        }
    }

    private void Awake()
    {
        _holder = transform.parent;
    }

    public bool Init(IngredientSO data)
    {
        this.Info = data;
        this._icon.sprite = Info.Icon;
        this.Type = Info.Type;
        _potCtrl.SetIngredSprite(data.Type, data.Material);
        return true;
    }

    protected virtual void OnTouch()
    {
        switch (_state)
        {
            case IngredientState.OnShelf:
                _curVolume = Info.Volume;
                ChangeState(IngredientState.SwitchOptions);
                break;
            case IngredientState.Idle:
                ChangeState(IngredientState.PourOut);
                break;
            case IngredientState.PourOut:
                ChangeState(IngredientState.Idle);
                break;
        }
    }

    public void ChangeState(IngredientState state)
    {
        if (state.Equals(_state)) return;
        _state = state;
        onChangeState?.Invoke(_state);
        LeanTween.cancel(_tweenId);
        _anim.gameObject.SetActive(false);
        switch (_state)
        {
            case IngredientState.Lock:
                Btn.interactable = false;
                break;
            case IngredientState.SwitchOptions:

                break;
            case IngredientState.OnShelf:
                Btn.interactable = true;
                transform.SetParent(_holder);
                transform.localPosition = Vector3.zero;
                transform.localEulerAngles = new Vector3(0, 0, 0);
                gameObject.SetActive(true);
                break;
            case IngredientState.Hide:
                Btn.interactable = false;
                transform.SetParent(_holder);
                transform.localPosition = Vector3.zero;
                gameObject.SetActive(false);
                break;
            case IngredientState.Idle:
                Btn.interactable = true;
                _icon.sprite = Info.Icon;
                transform.localEulerAngles = new Vector3(0, 0, 0);
                transform.SetParent(_attachment);
                transform.localPosition = Vector3.zero;
                break;
            case IngredientState.PourOut:
                Btn.interactable = true;
                transform.localEulerAngles = new Vector3(0, 0, Info.ToAngle);
                if (Info.IconOpen != null) _icon.sprite = Info.IconOpen;
                float time = _curVolume;
                _anim.gameObject.SetActive(true);
                _anim.transform.SetParent(_fallPos);
                _anim.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
                _anim.Play(Info.Icon.name);
                _tweenId = LeanTween.value(_curVolume, 0, _curVolume)
                    .setOnUpdate((float val) =>
                    {
                        float angle = Info.ToAngle + ((_curVolume / Info.Volume)) * (Info.FromAngle - Info.ToAngle);
                        transform.localEulerAngles = new Vector3(0, 0, angle);
                        _curVolume = val;
                        _anim.GetComponent<RectTransform>().eulerAngles = Vector3.zero;
                        _potCtrl.SetIngredientVolume(Type, _curVolume / Info.Volume);
                    })
                    .setOnComplete(() =>
                    {
                        ChangeState(IngredientState.Hide);
                    }).id;
                break;
        }

        _icon.SetNativeSize();
    }
}
