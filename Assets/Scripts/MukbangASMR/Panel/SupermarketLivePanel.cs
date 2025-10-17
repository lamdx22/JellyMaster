using Assets.SimpleLocalization.Scripts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SupermarketLivePanel : MonoBehaviour, IPanel
{
    [SerializeField] Button _phoneBtn;
    [SerializeField] float _delayToNext = 3f;
    [SerializeField] ParticleSystem _flash;
    [SerializeField] List<SupermarketItemMukbang> _itemMukbangs;
    [SerializeField] AlphaTweenAnim _alphaTweenAnim;
    [SerializeField] UIAnim _top;
    [SerializeField] TextMeshProUGUI _viewerTxt, _liveTxt;
    [SerializeField] CharacterCtrl _character;
    [SerializeField] Transform _showCoinPos;
    [SerializeField] CoinBarCtrl _coinBarCtrl;
    [SerializeField] VirtualViewerCtrl _virtualViewer;

    Texture2D _screenshot;
    UIAnimCtrl _animCtrl;

    int _countItem = 0;
    int _liveCoin;

    private void Awake()
    {
        _phoneBtn.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySoundEffect(GameManager.Instance.GameSound.GetSound("photo"));
            _flash.Stop();
            _flash.Play();
        });

        _liveCoin = GameManager.Instance.RewardSO.LiveSupermarketCoin;
        _itemMukbangs.ForEach(item => item.onDone += OnDone);
        _animCtrl = new UIAnimCtrl(GetComponentsInChildren<UIAnim>(true));
    }

    private void Start()
    {
        LocalizationManager.OnLocalizationChanged += Localization;
        Localization();
    }

    private void OnEnable()
    {
        _itemMukbangs.ForEach(item => item.gameObject.SetActive(false));
        _top.gameObject.SetActive(false);
    }

    void Localization()
    {
        string richText = "<color=#e10000>(1)</color>:<color=#3f2202>(2)</color>";
        string localization = LocalizationManager.Localize("Su.live");
        string[] texts = localization.Split(':');
        richText = richText.Replace("(1)", texts[0]);
        richText = richText.Replace("(2)", texts[1]);
        _liveTxt.text = richText;
    }

    public void ShowPanel(List<SupermarketItemSO> items)
    {
        items = items.OrderByDescending(item => item.GetIcon().rect.width * item.GetIcon().rect.height).ToList();
        _countItem = items.Count;
        for (int i = 0; i < items.Count && i < _itemMukbangs.Count; i++)
        {
            _itemMukbangs[i].Init(items[i]);
        }

        _coinBarCtrl.SetCoinTxt(UserData.Instance.Info.Coin - items.Sum(item => item.Price));
        StartCoroutine(RecordFrame());
    }

    void OnDone(ItemMukbang item)
    {
        var supermarketItem = item as SupermarketItemMukbang;
        var itemSo = supermarketItem.Item;

        int coin = itemSo.Price + (int)(itemSo.Price * (itemSo.BonusPercent * 0.01f));
        UIManager.Instance.CoinAnim.PlayAnim(_showCoinPos.transform.position, _coinBarCtrl.CoinIcon.transform.position, coin
            , true, false, () =>
        {
            _coinBarCtrl.AddCoin(coin, CoinBarCtrl.DefaultTime);
        });

        _countItem--;
        if (_countItem == 0)
        {
            var rewarSO = GameManager.Instance.RewardSO;
            int exp = rewarSO.ExpSupermarket;

            UserData.Instance.AddExp(exp);
            UserData.Instance.AddCoin((int)(itemSo.Price * (itemSo.BonusPercent * 0.01f)));
            LeanTween.delayedCall(_delayToNext, () =>
            {
                UIManager.Instance.ShowSupermarketEndLivePanel(_screenshot, _character.mPoint.position, _liveCoin, _virtualViewer.CurrentViewer);
            });
        }
    }

    IEnumerator RecordFrame()
    {
        yield return new WaitForSeconds(0.5f);
        yield return new WaitForEndOfFrame();
        //_screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        _screenshot = GameManager.Screenshot();
        Debug.Log($"Screenshot captured: {_screenshot.width}x{_screenshot.height}");
    }

    public void ShowIntro(Action onCompleted)
    {
        gameObject.SetActive(true);
        _alphaTweenAnim.PlayAnim();
        _animCtrl.PlayIntro(null);
        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, () =>
        {
            onCompleted?.Invoke();
            _top.gameObject.SetActive(true);
        });
    }

    public void ShowOuttro(Action onCompleted)
    {
        _animCtrl.PlayOuttro(() =>
        {
            onCompleted?.Invoke();
            gameObject.SetActive(false);
        });
    }
}
