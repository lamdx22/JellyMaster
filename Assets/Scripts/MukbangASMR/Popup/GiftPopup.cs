using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftPopup : Popup
{
    [SerializeField] Button _claimBtn;
    [SerializeField] TextMeshProUGUI _coinTxt;
    [SerializeField] Image _avt;
    [SerializeField] TimeProcessCtrl _processCtrl;
    [SerializeField] CoinBarCtrl _coinBarCtrl;

    int _coinReward;
    Action _onHideDone;

    protected override void Awake()
    {
        base.Awake();
        _claimBtn.onClick.AddListener(OnClaim);
    }

    public void ShowGift(Sprite avt, int coin, float timeLimit, Action callOnHideDone = null)
    {
        _coinReward = coin;
        _avt.sprite = avt;
        _processCtrl.StartTime(timeLimit, OnOutOfTime);
        _coinTxt.text = coin.ToString();

        _onHideDone = callOnHideDone;
        gameObject.SetActive(true);
    }

    void OnOutOfTime()
    {
        this.HidePopup(_onHideDone);
    }

    void OnClaim()
    {
        Vector2 fromPos = UIManager.Instance.GameCanvas.GetComponent<RectTransform>().rect.size / 2f;
        UserData.Instance.AddCoin(_coinReward);
        UIManager.Instance.CoinAnim.PlayAnim(fromPos, _coinBarCtrl.CoinIcon.rectTransform.position, _coinReward, true, true,
            () =>
            {
                _coinBarCtrl.AddCoin(_coinReward, CoinBarCtrl.DefaultTime);
            });
        this.HidePopup(_onHideDone);
    }
}
