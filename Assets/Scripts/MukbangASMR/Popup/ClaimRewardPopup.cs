using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClaimRewardPopup : Popup
{
    [SerializeField] SkeletonGraphic _skeleton;
    [SerializeField] Button _claimBtn;

    protected override void Awake()
    {
        base.Awake();
        _claimBtn.onClick.AddListener(() =>
        {
            this.HidePopup();
        });
    }

    public void ShowPanel(string item)
    {
        this.ShowPopup();
        StartCoroutine(WaitEnd(item));
    }

    IEnumerator WaitEnd(string item)
    {
        yield return new WaitForEndOfFrame();
        SpineUtils.SetSkins(_skeleton, new List<string>() { item });
    }
}
