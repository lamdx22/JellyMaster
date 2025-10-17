using Assets.SimpleLocalization.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PreCookingPanel : MonoBehaviour, IPanel
{
    [SerializeField] Sprite[] _botAvatarts;
    [SerializeField] TextArraySO _botNameData;
    [SerializeField] int _countToPlaySubGameplay;
    [SerializeField] ViewerRequestNotify _viewerRequest;
    [SerializeField] VirtualCommentCtrl _virtualComment;
    [SerializeField] Sprite _chatMain;
    [SerializeField] Button _makeJellyBtn;
    [SerializeField] PhoneCtrl _phoneCtrl;
    [SerializeField] AudioClip _soundMessage;
    [SerializeField] AudioClip _soundBMG;

    [SerializeField] float _timeToComment;
    [SerializeField] float _timeShowMessage;
    [SerializeField] float _delayShow;
    UIAnimCtrl _uiAnimCtrl;

    int _countPlayGame;

    private void Awake()
    {
        var uiAnims = GetComponentsInChildren<UIAnim>();
        _uiAnimCtrl = new UIAnimCtrl(uiAnims);
        _makeJellyBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowMakeJellyPanel();
        });

        var tutorial = Resources.FindObjectsOfTypeAll<TutorialCtrl>()
            .Where(t => t.gameObject.scene.isLoaded)
            .ToArray();
        //if (tutorial != null) tutorial.SetDoneTutorial();
    }

    private void OnEnable()
    {
        _countPlayGame++;
        _makeJellyBtn.interactable = false;
        _viewerRequest.gameObject.SetActive(false);
        _phoneCtrl.transform.localScale = Vector3.zero;

        _virtualComment.Clear();
        string cmt = LocalizationManager.Localize("L.welcome");
        _virtualComment.AddCmt(new Comment() { Content = cmt, FrameCmt = _chatMain, IsUser = true });
        _virtualComment.StartComment();

        AudioManager.Instance.PlayBMG(_soundBMG);
        ShowIntro(null);
    }

    private void OnDisable()
    {
        if (gameObject != null) LeanTween.cancel(gameObject);
    }

    void SetupForMakeJelly()
    {
        DataCache.RequestInfo = GetViewerRequest();
        _viewerRequest.SetRequest(DataCache.RequestInfo);

        LeanTween.delayedCall(gameObject, _timeToComment, () =>
        {
            _makeJellyBtn.interactable = true;
        });
        LeanTween.delayedCall(gameObject, _timeShowMessage, () =>
        {
            AudioManager.Instance.PlaySoundEffect(_soundMessage);

            _phoneCtrl.transform.LeanScale(Vector3.one, 0.5f).setOnComplete(() =>
            {
                _phoneCtrl.PlayNotice(() =>
                {
                    _phoneCtrl.transform.LeanScale(Vector3.zero, 0.5f).setOnComplete(() =>
                    {
                        _viewerRequest.gameObject.SetActive(true);
                    }).setEase(LeanTweenType.easeInBack);
                });
            }).setEase(LeanTweenType.easeOutBack);
        });
    }

    public void ShowIntro(Action callbackOnComplete)
    {
        gameObject.SetActive(true);
        _uiAnimCtrl.PlayIntro(() =>
        {
            callbackOnComplete?.Invoke();
            SetupForMakeJelly();
        });
    }

    public void ShowOuttro(Action callbackOnComplete)
    {
        _uiAnimCtrl.PlayOuttro(() =>
        {
            callbackOnComplete?.Invoke();
            gameObject.SetActive(false);
        });
    }

    ViewerRequest GetViewerRequest()
    {
        ViewerRequest request = new ViewerRequest();
        List<DecorItemSO> items = new List<DecorItemSO>();

        var jellywaters = DecorItemData.GetDecorItemByType(DecorType.Jellywater)
            .ToList()
            .Where(item => SuitableItem(item))
            .ToArray();
        var molds = DecorItemData.GetDecorItemByType(DecorType.Mold)
            .ToList()
            .Where(item => SuitableItem(item))
            .ToArray();
        var topping1s = DecorItemData.GetDecorItemByType(DecorType.Topping1)
            .ToList()
            .Where(item => SuitableItem(item))
            .ToArray();

        items.Add(DecorItemData.GetDecorItemByType(DecorType.Plate)[0]);
        items.Add(RandomUtils.Random(jellywaters));
        items.Add(RandomUtils.Random(molds));
        items.Add(RandomUtils.Random(topping1s));

        var rewardSO = GameManager.Instance.RewardSO;
        int ranIndex = UnityEngine.Random.Range(0, rewardSO.DonateCoins.Length);
        int coinReward = rewardSO.ViewerRequestCoins[ranIndex];

        request.Items = items;
        request.Reward = coinReward;

        request.BotAvt = RandomUtils.Random(_botAvatarts);
        request.BotName = RandomUtils.Random(_botNameData.Texts);

        return request;
    }

    bool SuitableItem(DecorItemSO item)
    {
        if (LevelUtils.GetUserLevel() < item.LevelRequire) return false;
        return item.UnlockType == UnlockType.Free || UserData.Instance.IsOwnedItem(item.name);
    }
}
