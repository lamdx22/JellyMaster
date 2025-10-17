using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PayPanel : MonoBehaviour, IPanel
{
    [SerializeField] PayMachineCtrl _payMachineCtrl;
    [SerializeField] Button _doneBtn, _xBtn;
    [SerializeField] float _timeToNext = 2.5f;
    [SerializeField] AlphaTweenAnim _alphaTweenAnim;
    [SerializeField] CoinBarCtrl _coinBarCtrl;

    List<SupermarketItemSO> _items;

    private void Awake()
    {
        _doneBtn.onClick.AddListener(() =>
        {
            _doneBtn.gameObject.SetActive(false);
            _payMachineCtrl.CurScreen = PayScreen.Thank;

            _coinBarCtrl.AddCoin(-_items.Sum(item => item.Price), CoinBarCtrl.DefaultTime);

            LeanTween.delayedCall(_timeToNext, () =>
            {
                UIManager.Instance.ShowSupermarketLivePanel(_items);
            });
        });

        _xBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.AskPopup.ShowPopup(null, (bool result) =>
            {
                if (result)
                {
                    UIManager.Instance.SupermarketToHome();
                }
            });
        });
    }

    private void OnEnable()
    {
        _doneBtn.gameObject.SetActive(false);
    }

    public void ShowPanel(List<SupermarketItemSO> items)
    {
        _items = items;
        _payMachineCtrl.SetItems(items);
    }

    public void ShowIntro(Action onCompleted)
    {
        gameObject.SetActive(true);
        _alphaTweenAnim.PlayAnim();
        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, onCompleted);
    }

    public void ShowOuttro(Action onCompleted)
    {
        _alphaTweenAnim.PlayAnim();
        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, onCompleted);
    }
}
