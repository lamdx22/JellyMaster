using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class AlphaTweenAnim : MonoBehaviour
{
    [SerializeField] protected LeanTweenType _ease;
    [SerializeField] protected int _loopCount = 0;
    [SerializeField] protected float _duration;
    [SerializeField] protected bool _playOnActive = true;
    [SerializeField] float _from = 0, _to = 1f;

    CanvasGroup _canvasGroup;

    public float Duration => _duration;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (_playOnActive)
        {
            PlayAnim();
        }
    }

    public virtual void PlayAnim()
    {
        LTDescr tween = null;

        _canvasGroup.alpha = _from;
        tween = _canvasGroup.LeanAlpha(_to, _duration).setEase(_ease);

        if (_loopCount == -1)
        {
            tween.setLoopPingPong();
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
        _canvasGroup.alpha = _to;
        tween = _canvasGroup.LeanAlpha(_from, _duration).setEase(_ease);
    }
}
