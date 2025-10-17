using Spine;
using Spine.Unity;
using UnityEngine;

public class CharacterCtrl : MonoBehaviour
{
    [SerializeField] SkeletonGraphic _skeleton;
    [SerializeField] RectTransform _mPoint;

    public SkeletonGraphic Skeleton => _skeleton;
    public RectTransform mPoint => _mPoint;

    public TrackEntry PlayAnimByName(string animName, bool loop, Spine.AnimationState.TrackEntryDelegate callbackOnComplete = null)
    {
        var trackEntry = _skeleton.AnimationState.SetAnimation(0, animName, loop);
        if (!loop && callbackOnComplete != null) trackEntry.Complete += callbackOnComplete;

        return trackEntry;
    }
}
