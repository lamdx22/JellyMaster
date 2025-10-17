using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndLivePanel : MonoBehaviour, IPanel
{
    [SerializeField] Button _claimBtn, _noThankBtn;
    [SerializeField] TextMeshProUGUI _coinTxt, _coinBonusTxt, _viewerTxt;
    [SerializeField] RandBonusBar _randBonus;
    [SerializeField] Screenshot _screenshoot;
    [SerializeField] CoinBarCtrl _coinBarCtrl;
    [SerializeField] UIAnim _bottom;
    [SerializeField] AudioClip _sound;
    [SerializeField] RawImage _screenshot;
    [SerializeField] AlphaTweenAnim _alphaTweenAnim;

    int _coinReward;

    private void Awake()
    {
        Vector2 posCoin = UIManager.Instance.GameCanvas.GetComponent<RectTransform>().rect.size / 2f;
        _claimBtn.onClick.AddListener(() =>
        {
            _randBonus.StopPoint();
            int coin = (int)(_coinReward * _randBonus.GetCurrentBonus());
            UserData.Instance.AddCoin(coin);
            UIManager.Instance.CoinAnim.PlayAnim(posCoin, _coinBarCtrl.CoinIcon.transform.position
            , coin, true, true, () =>
            {
                _coinBarCtrl.AddCoin(coin, CoinBarCtrl.DefaultTime);
            },
            () =>
            {
                //UIManager.Instance.SupermarketToHome();
            });
        });

        _noThankBtn.onClick.AddListener(() =>
        {
            _randBonus.StopPoint();
            UserData.Instance.AddCoin(_coinReward);
            UIManager.Instance.CoinAnim.PlayAnim(posCoin, _coinBarCtrl.CoinIcon.transform.position
            , _coinReward, true, true, () =>
            {
                _coinBarCtrl.AddCoin(_coinReward, CoinBarCtrl.DefaultTime);
            },
            () =>
            {
                //UIManager.Instance.SupermarketToHome();
            });
        });
    }

    private void OnEnable()
    {
        _screenshoot.gameObject.SetActive(false);
        FirebaseTrackingEvent.LogLevelComplete((int)GameTimer.Instance.ElapsedTime);
        GameTimer.Instance.StopTimer();
        _randBonus.RunPoint();
    }

    private void Update()
    {
        _coinBonusTxt.text = (_randBonus.GetCurrentBonus() * _coinReward).ToString();
    }

    public void ShowPanel(Texture2D texture, Vector2 position, int coin, int viewer)
    {
        //if (DataCache.IsLevelUp)
        //{
        //    UIManager.Instance.LevelUpPanel.ShowPopup();
        //    DataCache.IsLevelUp = false;
        //}

        _coinReward = coin;
        _coinTxt.text = coin.ToString();
        _viewerTxt.text = "+" + viewer.ToString("#,##0") + "followers";
        _screenshoot.SetInfo(texture, position);
        _screenshoot.gameObject.SetActive(true);
        _bottom.gameObject.SetActive(true);
    }

    public void ShowIntro(Action onCompleted)
    {
        gameObject.SetActive(true);
        _alphaTweenAnim.PlayAnim();

        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, onCompleted);
    }

    public void ShowOuttro(Action onCompleted)
    {

    }
}
