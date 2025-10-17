using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class NotEnoughMoneyPopup : Popup
{
    [SerializeField] SkeletonGraphic _bunny;
    [SerializeField] Button _shopBtn;

    protected override void Awake()
    {
        base.Awake();
        _shopBtn.onClick.AddListener(() =>
        {
            this.HidePopup(() =>
            {

            });
        });
    }

    private void OnEnable()
    {
        _bunny.AnimationState.SetAnimation(0, "animation", false);
    }
}
