using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinishedPanel : MonoBehaviour, IPanel
{
    [SerializeField] Image _background;
    [SerializeField] Button _claimBtn, _noThankBtn;
    [SerializeField] TextMeshProUGUI _coinTxt, _coinBonusTxt, _heartTxt, _cmtTxt;
    [SerializeField] RandBonusBar _randBonus;
    [SerializeField] Screenshot _screenshoot;
    [SerializeField] RectTransform _coinFlyTarget;
    [SerializeField] CoinBarCtrl _coinBarCtrl;
    [SerializeField] UIAnim _bottom;
    [SerializeField] AudioClip _sound;

    [SerializeField] float _delayShowIMG;

    int _coinReward;
    UIAnimCtrl _uiAnimCtrl;

    private void Awake()
    {
        var uiAnims = GetComponentsInChildren<UIAnim>();
        _uiAnimCtrl = new UIAnimCtrl(uiAnims);

        Vector2 posCoin = UIManager.Instance.GameCanvas.GetComponent<RectTransform>().rect.size / 2f;
        _claimBtn.onClick.AddListener(() =>
        {
            _randBonus.StopPoint();
            int coin = (int)(_coinReward * _randBonus.GetCurrentBonus());
            UserData.Instance.AddCoin(coin);
            UIManager.Instance.CoinAnim.PlayAnim(posCoin, _coinFlyTarget.position
            , coin, true, true, () =>
            {
                _coinBarCtrl.AddCoin(coin, CoinBarCtrl.DefaultTime);
            },
            () =>
            {
                //UIManager.Instance.ShowHomePanel();
            });
        });

        _noThankBtn.onClick.AddListener(() =>
        {
            _randBonus.StopPoint();
            UserData.Instance.AddCoin(_coinReward);
            UIManager.Instance.CoinAnim.PlayAnim(posCoin, _coinFlyTarget.position
            , _coinReward, true, true, () =>
            {
                _coinBarCtrl.AddCoin(_coinReward, CoinBarCtrl.DefaultTime);
            },
            () =>
            {
                //UIManager.Instance.ShowHomePanel();
            });
        });
    }

    private void OnEnable()
    {
        AudioManager.Instance.PlaySoundEffect(_sound);
        //FirebaseTrackingEvent.LogCheckPointEvent(AdsManager.LEVEL);
        FirebaseTrackingEvent.LogLevelComplete((int)GameTimer.Instance.ElapsedTime);
        GameTimer.Instance.StopTimer();
        _randBonus.RunPoint();
    }

    private void Update()
    {
        _coinBonusTxt.text = (_randBonus.GetCurrentBonus() * _coinReward).ToString();
    }

    public void ShowIntro(Action callbackOnComplete)
    {
        gameObject.SetActive(true);
        _uiAnimCtrl.PlayIntro(callbackOnComplete);
    }

    public void ShowOuttro(Action callbackOnComplete)
    {
        _uiAnimCtrl.PlayOuttro(() =>
        {
            callbackOnComplete?.Invoke();
            gameObject.SetActive(false);
        });
    }

    public void ShowPanel(Texture2D screenshotImage, Vector2 position, int coin)
    {
        if (DataCache.IsLevelUp)
        {
            UIManager.Instance.LevelUpPanel.ShowPopup();
            DataCache.IsLevelUp = false;
        }

        _coinReward = coin;
        _coinTxt.text = coin.ToString();
        _screenshoot.SetInfo(screenshotImage, position);
        _heartTxt.text = TT.Utils.MoneyToString(UnityEngine.Random.Range(500, 10000));
        _cmtTxt.text = TT.Utils.MoneyToString(UnityEngine.Random.Range(500, 10000));
        _screenshoot.gameObject.SetActive(false);
        _bottom.gameObject.SetActive(false);
        gameObject.SetActive(true);
        LeanTween.delayedCall(gameObject, _background.GetComponent<AlphaTweenAnim>().Duration, () =>
        {
            _screenshoot.gameObject.SetActive(true);
            _bottom.gameObject.SetActive(true);
            _bottom.ShowIntro(null);
        });
    }
}
