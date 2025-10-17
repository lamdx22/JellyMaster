using UnityEngine;

public class TweenScale : MonoBehaviour
{
    [SerializeField] protected Vector3 _startScale, _toScale;
    [SerializeField] float _time, _delayShow;
    [SerializeField] LeanTweenType _easeType;
    [SerializeField] bool _playOnEnable = true;


    private void OnEnable()
    {
        if (!_playOnEnable) return;
        transform.localScale = _startScale;
        LeanTween.delayedCall(gameObject.gameObject, _delayShow, () =>
        {
            transform.LeanScale(_toScale, _time).setEase(_easeType);
        });
    }

    private void OnDisable()
    {
        if (gameObject != null)
        {
            LeanTween.cancel(gameObject);
        }
    }
}
