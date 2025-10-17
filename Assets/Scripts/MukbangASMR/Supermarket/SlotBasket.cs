using System;
using UnityEngine;
using UnityEngine.UI;

public class SlotBasket : MonoBehaviour
{
    [Header("Put in")]
    [SerializeField] float _timeMove;
    [SerializeField] LeanTweenType _moveEase;
    [Header("Take out")]
    [SerializeField] float _timeFly;
    [SerializeField] Vector3 _flyHigh = new Vector3(0, 250, 0);
    [SerializeField] LeanTweenType _fadeEase = LeanTweenType.easeInExpo;
    public Image Icon;
    public SupermarketItemSO Item;

    public void SetItem(SupermarketItemSO item, Transform from, Action onDone)
    {
        Icon.gameObject.SetActive(true);
        Icon.transform.position = from.position;
        Icon.transform.localScale = from.parent.localScale;
        Icon.GetComponent<CanvasGroup>().alpha = 1f;

        this.Item = item;
        Icon.sprite = item.GetIcon();
        Icon.SetNativeSize();
        var seq = LeanTween.sequence();
        Icon.transform
            .LeanMoveLocal(Vector3.zero, _timeMove)
            .setEase(_moveEase)
            .setOnComplete(onDone);
    }

    public void TakeOut(Action onDone)
    {
        Item = null;
        Icon.transform.LeanMoveLocal(_flyHigh, _timeFly).setOnComplete(() =>
        {
            Icon.gameObject.SetActive(false);
        });
        Icon.GetComponent<CanvasGroup>().LeanAlpha(0, _timeFly).setEase(_fadeEase);
    }
}
