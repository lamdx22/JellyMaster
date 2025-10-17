using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class PhoneLiveCtrl : MonoBehaviour
{
    [SerializeField] ScrollRect _scrollRect;
    [SerializeField] RectTransform _charm;
    [SerializeField] SkeletonGraphic _skeletonGraphic;
    [SerializeField] string[] _animList;
    [SerializeField] float _convertAngle = 40000f;

    [SerializeField] float _minAngle = -30f, _maxAngle = 10f;

    bool _canPlayAnim = true;
    int _lastIndex = -1;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (_canPlayAnim)
            {
                _canPlayAnim = false;
                _skeletonGraphic.AnimationState.SetAnimation(0, GetRandAnim(), false)
                .Complete += (TrackEntry track) =>
                {
                    _skeletonGraphic.AnimationState.SetAnimation(0, "idle", true);
                    _canPlayAnim = true;
                };
            }
        });
    }

    private void Update()
    {
        float percent = Mathf.Clamp01(Mathf.Abs(_scrollRect.velocity.x / _convertAngle));
        float angle = Mathf.Clamp(_scrollRect.velocity.x * percent, _minAngle, _maxAngle);
        _charm.transform.eulerAngles = new Vector3(0, 0, angle);
    }

    string GetRandAnim()
    {
        if (_animList.Length == 1) return _animList[0];
        int randIndex = UnityEngine.Random.Range(0, _animList.Length);
        while (randIndex == _lastIndex) randIndex = UnityEngine.Random.Range(0, _animList.Length);
        _lastIndex = randIndex;
        return _animList[randIndex];
    }
}
