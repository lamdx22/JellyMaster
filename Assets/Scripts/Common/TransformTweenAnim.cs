using UnityEngine;

public enum TweenType { Scale, Move, LocalMove, Rotate, LocalRotate };
public enum LoopType { Pingpong, Clamp }
public class TransformTweenAnim : MonoBehaviour
{
    [SerializeField] protected TweenType _type;
    [SerializeField] protected LeanTweenType _ease;
    [SerializeField] protected LoopType _loopType = LoopType.Pingpong;
    [SerializeField] protected int _loopCount = 0;
    [SerializeField] protected float _duration;
    [SerializeField] protected bool _playOnActive = true;
    [SerializeField] Vector3 _fromValue, _toValue;

    protected RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (_playOnActive)
        {
            PlayAnim();
        }
    }

    private void OnDisable()
    {
        if (gameObject != null) LeanTween.cancel(gameObject);
    }

    public virtual void PlayAnim()
    {
        LTDescr tween = null;
        switch (_type)
        {
            case TweenType.Scale:
                transform.localScale = _fromValue;
                tween = transform.LeanScale(_toValue, _duration).setEase(_ease).setLoopCount(_loopCount);
                break;
            case TweenType.Move:
                if (_rectTransform != null)
                {
                    _rectTransform.anchoredPosition = _fromValue;
                    tween = LeanTween.value(gameObject, _fromValue, _toValue, _duration).setOnUpdate((Vector3 val) =>
                    {
                        _rectTransform.anchoredPosition = val;
                    }).setEase(_ease).setLoopPingPong().setLoopCount(_loopCount);
                }
                else
                {
                    transform.position = _fromValue;
                    tween = transform.LeanMove(_toValue, _duration).setEase(_ease);
                }
                break;
            case TweenType.LocalMove:
                if (_rectTransform != null)
                {
                    _rectTransform.anchoredPosition = _fromValue;
                    tween = LeanTween.value(gameObject, _fromValue, _toValue, _duration).setOnUpdate((Vector3 val) =>
                    {
                        _rectTransform.anchoredPosition = val;
                    }).setEase(_ease).setLoopPingPong().setLoopCount(_loopCount);
                }
                else
                {
                    transform.localPosition = _fromValue;
                    tween = transform.LeanMoveLocal(_toValue, _duration).setEase(_ease);
                }
                break;
            case TweenType.Rotate:

                tween = LeanTween.value(gameObject, _fromValue, _toValue, _duration)
                    .setOnUpdate((Vector3 val) =>
                    {
                        transform.eulerAngles = val;
                    })
                    .setEase(_ease);
                //tween = transform.LeanRotate(_toValue, _duration).setEase(_ease);
                break;
            case TweenType.LocalRotate:
                tween = transform.LeanRotate(transform.localEulerAngles + _toValue, _duration).setEase(_ease);
                break;
        }

        if (_loopCount == -1)
        {
            /*tween.setLoopPingPong();
            tween.setLoopClamp();*/

            switch (_loopType)
            {
                case LoopType.Pingpong:
                    tween.setLoopPingPong();
                    break;
                case LoopType.Clamp:
                    tween.setLoopClamp();
                    break;
            }
        }
        else
        {
            tween.setLoopCount(_loopCount);
        }
    }

    public virtual void Revert()
    {
        if (_loopCount == -1) return;

        LTDescr tween = null;
        switch (_type)
        {
            case TweenType.Scale:
                transform.localScale = _toValue;
                tween = transform.LeanScale(_fromValue, _duration).setEase(_ease).setLoopCount(_loopCount);
                break;
            case TweenType.Move:
                if (_rectTransform != null)
                {
                    _rectTransform.anchoredPosition = _toValue;
                    tween = LeanTween.value(gameObject, _toValue, _fromValue, _duration).setOnUpdate((Vector3 val) =>
                    {
                        _rectTransform.anchoredPosition = val;
                    }).setEase(_ease).setLoopPingPong().setLoopCount(_loopCount);
                }
                else
                {
                    transform.position = _toValue;
                    tween = transform.LeanMove(_fromValue, _duration).setEase(_ease);
                }
                break;
            case TweenType.LocalMove:
                if (_rectTransform != null)
                {
                    _rectTransform.anchoredPosition = _toValue;
                    tween = LeanTween.value(gameObject, _toValue, _fromValue, _duration).setOnUpdate((Vector3 val) =>
                    {
                        _rectTransform.anchoredPosition = val;
                    }).setEase(_ease).setLoopPingPong().setLoopCount(_loopCount);
                }
                else
                {
                    transform.localPosition = _toValue;
                    tween = transform.LeanMoveLocal(_fromValue, _duration).setEase(_ease);
                }
                break;
            case TweenType.Rotate:
                transform.eulerAngles = _toValue;
                tween = transform.LeanRotate(_fromValue, _duration).setEase(_ease);
                break;
            case TweenType.LocalRotate:
                /*transform.localEulerAngles = _fromValue;
                transform.leanro(_toValue, _duration).setEase(_ease);*/
                break;
        }
    }
}
