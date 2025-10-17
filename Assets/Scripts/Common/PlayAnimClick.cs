using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class PlayAnimClick : MonoBehaviour
{
    [SerializeField] SkeletonGraphic _skeleton;
    [SerializeField] string[] _animList;
    [SerializeField] string _defaultAnim;
    [SerializeField] bool _waitOnDone;

    bool _canPlayAnim = true;
    int _lastIndex = -1;

    private void Awake()
    {
        var btn = GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            if (_canPlayAnim)
            {
                _canPlayAnim = false;
                _skeleton.AnimationState.SetAnimation(0, GetRandAnim(), false)
                .Complete += (TrackEntry track) =>
                {
                    _skeleton.AnimationState.SetAnimation(0, _defaultAnim, true);
                    _canPlayAnim = true;
                };
            }
        });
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
