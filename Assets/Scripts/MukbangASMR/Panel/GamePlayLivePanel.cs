using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayLivePanel : MonoBehaviour, IPanel
{
    [SerializeField] VirtualCommentCtrl _virtualCommentCtrl;
    [SerializeField] Sprite _chatFrame;
    [SerializeField] TMP_InputField _inputField;
    [SerializeField] CharacterCtrl _character;
    [SerializeField] CoinBarCtrl _coinBarCtrl;
    [SerializeField] Image _overlay;
    [SerializeField] float _delayToNext;
    [SerializeField] AudioClip _bgm;
    [Header("Viewer Request")]
    [SerializeField] float _delayToShow = 2f;
    [SerializeField] ViewerRequestNotify _viewerRequest;
    [Header("Donate Info")]
    [SerializeField] float _timePerDonate;
    [SerializeField] Sprite _donateFrame;
    [SerializeField] TextArraySO _botNames;
    [SerializeField] List<Sprite> _botIcons;
    [SerializeField] PhoneCtrl _phone;
    [SerializeField] GiftPopup _giftPopup;
    [Header("Gift")]
    [SerializeField] float _delayShowGift = 4f;
    [SerializeField] float _timeStay = 5f;

    [Header("Jelly")]
    [SerializeField] List<Transform> _attachments;
    [SerializeField] JellyMukbang _jellyMukbangPrefab;
    [Header("Screenshot")]
    [SerializeField] GameObject[] _hideOnScreenshot;

    [SerializeField] bool _fakeStart;
    [SerializeField] DecorItemSO _mold;
    [SerializeField] DecorItemSO _color;
    [SerializeField] List<DecorItemSO> _decorItems;
    [SerializeField] SupermarketItemSO[] _supermarketItemSOes;
    [SerializeField] SupermarketItemMukbang[] _supermarketItemMukbangs;

    List<ItemMukbang> _mukbangItems = new List<ItemMukbang>();
    Coroutine _coroutine;
    UIAnimCtrl _uiAnimCtrl;

    Texture2D _screenshot;

    private void Awake()
    {
        var uiAnims = GetComponentsInChildren<UIAnim>();
        _uiAnimCtrl = new UIAnimCtrl(uiAnims);

        var rewardSO = GameManager.Instance.RewardSO;

        _inputField.onSubmit.AddListener((string content) =>
        {
            if (_inputField.text != string.Empty)
            {
                _virtualCommentCtrl.AddCmt(new Comment() { Content = content, FrameCmt = _chatFrame, IsUser = true });
                _inputField.text = "";
            }
        });
    }

    private void OnEnable()
    {
        _virtualCommentCtrl.StartComment();
        _phone.gameObject.SetActive(false);
        _giftPopup.gameObject.SetActive(false);
        AudioManager.Instance.PlayBMG(_bgm);
    }

    private void Start()
    {
        for (int i = 0; i < _supermarketItemMukbangs.Length; i++)
        {
            var item = _supermarketItemMukbangs[i];
            if (item != null)
            {
                _mukbangItems.Add(item);
                item.Init(_supermarketItemSOes[i]);
                item.onDone += OnDone;
            }
        }
    }

    private void OnDisable()
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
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

    IEnumerator RecordFrame()
    {
        yield return new WaitForSeconds(0.75f);
        yield return new WaitForEndOfFrame();
        //_screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        _screenshot = GameManager.Screenshot();
        SetActiveHideObjects(true);
    }

    public void ShowPanel()
    {
        gameObject.SetActive(true);
        _mukbangItems = new List<ItemMukbang>();

        // destroy old items
        for (int i = 0; i < _attachments.Count; i++)
        {
            while (_attachments[i].childCount > 0)
                DestroyImmediate(_attachments[i].GetChild(0).gameObject);
        }

        SetupForMainGamePlay(DataCache.LiveItem.Item1, DataCache.LiveItem.Item2);

        // setup for screenshot
        SetActiveHideObjects(false);
        StartCoroutine(RecordFrame());
        _overlay.raycastTarget = false;
    }

    void SetupForMainGamePlay(MukbangItemSO item, List<DecorItemSO> decorItems)
    {
        // init jelly item mukbang
        //for (int i = 0; i < _attachments.Count; i++)
        //{
        //    var jellyItem = Instantiate(_jellyMukbangPrefab, _attachments[i]);

        //    jellyItem.Init(item, decorItems);
        //    jellyItem.onDone += OnDone;
        //    _mukbangItems.Add(jellyItem);
        //}

        // check viewer request
        if (DataCache.RequestInfo != null && DataCache.RequestInfo.Equals(new ViewerRequest() { Items = decorItems }))
        {
            LeanTween.delayedCall(_delayToShow, () =>
            {
                _viewerRequest.gameObject.SetActive(true);
                var uiAnim = _viewerRequest.GetComponent<UIAnim>();
                _viewerRequest.SetRequest(DataCache.RequestInfo);
                uiAnim.ShowIntro(null);
                LeanTween.delayedCall(1f, () =>
                {
                    uiAnim.ShowOuttro(() =>
                    {
                        _viewerRequest.gameObject.SetActive(false);
                        Vector2 posCoin = UIManager.Instance.GameCanvas.GetComponent<RectTransform>().rect.size / 2f;
                        UIManager.Instance.CoinAnim.PlayAnim(posCoin, _coinBarCtrl.CoinIcon.rectTransform.position, DataCache.RequestInfo.Reward, true, false,
                            () =>
                            {
                                _coinBarCtrl.AddCoin(DataCache.RequestInfo.Reward, CoinBarCtrl.DefaultTime);
                            }, null);
                    });
                });
            });
        }

        // show gift reward
        LeanTween.delayedCall(_delayShowGift, () =>
        {
            var rewardSO = GameManager.Instance.RewardSO;

            int ranIndex = UnityEngine.Random.Range(0, rewardSO.DonateCoins.Length);
            int coinReward = rewardSO.DonateCoins[ranIndex];
            _phone.gameObject.SetActive(true);
            _phone.PlayNotice(() =>
            {
                _giftPopup.ShowGift(RandomUtils.Random(_botIcons.ToArray()), coinReward, _timeStay, () =>
                {
                    _phone.HidePhone();
                });
            });
        });
    }

    void SetActiveHideObjects(bool active)
    {
        for (int i = 0; i < _hideOnScreenshot.Length; i++) _hideOnScreenshot[i].SetActive(active);
    }

    void OnDone(ItemMukbang item)
    {
        if (!_mukbangItems.Any(item1 => !item1.IsDone))
        {
            _overlay.raycastTarget = true;
            LeanTween.delayedCall(_delayToNext, () =>
            {
                var rewarSO = GameManager.Instance.RewardSO;
                int exp = DataCache.IsPlayMainGamePlay ? rewarSO.ExpGamePlay : rewarSO.ExpSubGamePlay;
                int coin = rewarSO.MakeJellyCoin;

                UserData.Instance.AddExp(exp);
                UIManager.Instance.ShowFinishPanel(_screenshot, _character.mPoint.position, coin);
            });
        }
    }
}
