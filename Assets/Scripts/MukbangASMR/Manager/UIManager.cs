
using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : SingletonDontDestroy<UIManager>
{
    #region Properties
    PreCookingPanel _preCookingPanel;
    MakeJellyPanel _makeJellyPanel;
    JellyDecorPanel _jellyDecorPanel;
    GamePlayLivePanel _gamePlayLivePanel;
    ViewerRequestPopup _missionPopup;
    TransitionPanel _transitionPanel;
    CompletedPanel _completedPanel;
    GiftPopup _giftPopup;
    LevelUpPanel _levelUpPanel;
    ClaimCoinCtrl _claimCoinAnim;
    FadeTransition _fadeTransition;
    FinishedPanel _finishedPanel;
    Canvas _canvas;
    ViewerRequestPopup _viewerRequest;
    SupermarketPanel _supermarketPanel;
    PayPanel _payPanel;
    SupermarketLivePanel _supermarketLivePanel;
    EndLivePanel _endLivePanel;
    RateUsPopup _rateUsPopup;
    ClaimRewardPopup _claimRewardPopup;
    NotifyCtrl _notifyCtrl;
    SpecialPopup _specialPopup;
    AskPopup _askPopup;
    TouchScreenCtrl _touchScreenCtrl;

    RectTransform _rectCanvas;
    #endregion

    #region Get Property

    private void Start()
    {
        if (DataCache.LiveItem == null)
        {
            Debug.LogWarning("UIManager: DataCache.LiveItem is null. GamePlayLivePanel.ShowPanel expects DataCache.LiveItem to be set. Set DataCache.LiveItem before starting or disable this flag.");
        }
        //ShowGamePlayLivePanel();
    }

    public TouchScreenCtrl TouchScreen
    {
        get
        {
            if (_touchScreenCtrl == null)
                _touchScreenCtrl = GetComponentInChildren<TouchScreenCtrl>(true);
            return _touchScreenCtrl;
        }
    }

    public AskPopup AskPopup
    {
        get
        {
            if (_askPopup == null)
                _askPopup = GetComponentInChildren<AskPopup>(true);

            return _askPopup;
        }
    }

    public SpecialPopup SpecialPopup
    {
        get
        {
            if (_specialPopup == null)
                _specialPopup = GetComponentInChildren<SpecialPopup>(true);
            return _specialPopup;
        }
    }


    public NotifyCtrl Notify
    {
        get
        {
            if (_notifyCtrl == null)
                _notifyCtrl = GetComponentInChildren<NotifyCtrl>(true);
            return _notifyCtrl;
        }
    }

    public ClaimRewardPopup ClaimReward
    {
        get
        {
            if (_claimRewardPopup == null)
                _claimRewardPopup = GetComponentInChildren<ClaimRewardPopup>(true);
            return _claimRewardPopup;
        }
    }

    public RateUsPopup RateUs
    {
        get
        {
            if (_rateUsPopup == null)
                _rateUsPopup = GetComponentInChildren<RateUsPopup>(true);
            return _rateUsPopup;
        }
    }

    public EndLivePanel EndLive
    {
        get
        {
            if (_endLivePanel == null)
                _endLivePanel = GetComponentInChildren<EndLivePanel>(true);
            return _endLivePanel;
        }
    }

    public SupermarketLivePanel SupermarketLive
    {
        get
        {
            if (_supermarketLivePanel == null)
                _supermarketLivePanel = GetComponentInChildren<SupermarketLivePanel>(true);
            return _supermarketLivePanel;
        }
    }

    public PayPanel PayPanel
    {
        get
        {
            if (_payPanel == null)
                _payPanel = GetComponentInChildren<PayPanel>(true);
            return _payPanel;
        }
    }

    public Vector2 CanvasSize
    {
        get
        {
            if (_rectCanvas == null)
                _rectCanvas = GameCanvas.GetComponent<RectTransform>();
            return _rectCanvas.rect.size;
        }
    }

    public SupermarketPanel Supermarket
    {
        get
        {
            if (_supermarketPanel == null)
                _supermarketPanel = GetComponentInChildren<SupermarketPanel>(true);
            return _supermarketPanel;
        }
    }

    public ViewerRequestPopup ViewerRequest
    {
        get
        {
            if (_viewerRequest == null)
                _viewerRequest = GetComponentInChildren<ViewerRequestPopup>(true);
            return _viewerRequest;
        }
    }

    public Canvas GameCanvas
    {
        get
        {
            if (_canvas == null) _canvas = GetComponent<Canvas>();
            return _canvas;
        }
    }

    public FinishedPanel FinishedPanel
    {
        get
        {
            if (_finishedPanel == null) _finishedPanel = GetComponentInChildren<FinishedPanel>(true);
            return _finishedPanel;
        }
    }

    public ClaimCoinCtrl CoinAnim
    {
        get
        {
            if (_claimCoinAnim == null) _claimCoinAnim = GetComponentInChildren<ClaimCoinCtrl>(true);
            return _claimCoinAnim;
        }
    }

    public LevelUpPanel LevelUpPanel
    {
        get
        {
            if (_levelUpPanel == null) _levelUpPanel = GetComponentInChildren<LevelUpPanel>(true);
            return _levelUpPanel;
        }
    }

    public GiftPopup GiftPopup
    {
        get
        {
            if (_giftPopup == null) _giftPopup = GetComponentInChildren<GiftPopup>(true);
            return _giftPopup;
        }
    }

    public PreCookingPanel PreCooking
    {
        get
        {
            if (_preCookingPanel == null) _preCookingPanel = GetComponentInChildren<PreCookingPanel>(true);
            return _preCookingPanel;
        }
    }

    public MakeJellyPanel MakeJelly
    {
        get
        {
            if (_makeJellyPanel == null) _makeJellyPanel = GetComponentInChildren<MakeJellyPanel>(true);
            return _makeJellyPanel;
        }
    }

    public JellyDecorPanel JellyDecor
    {
        get
        {
            if (_jellyDecorPanel == null) _jellyDecorPanel = GetComponentInChildren<JellyDecorPanel>(true);
            return _jellyDecorPanel;
        }
    }

    public GamePlayLivePanel GamePlayLive
    {
        get
        {
            if (_gamePlayLivePanel == null) _gamePlayLivePanel = GetComponentInChildren<GamePlayLivePanel>(true);
            return _gamePlayLivePanel;
        }
    }

    public ViewerRequestPopup MissionPopup
    {
        get
        {
            if (_missionPopup == null) _missionPopup = GetComponentInChildren<ViewerRequestPopup>(true);
            return (_missionPopup);
        }
    }

    public TransitionPanel Transition
    {
        get
        {
            if (_transitionPanel == null) _transitionPanel = GetComponentInChildren<TransitionPanel>(true);
            return _transitionPanel;
        }
    }

    public CompletedPanel Completed
    {
        get
        {
            if (_completedPanel == null) _completedPanel = GetComponentInChildren<CompletedPanel>(true);
            return _completedPanel;
        }
    }

    public FadeTransition FadeTransition
    {
        get
        {
            if (_fadeTransition == null) _fadeTransition = GetComponentInChildren<FadeTransition>(true);
            return _fadeTransition;
        }
    }
    #endregion

    #region Method
    public void ShowPartimeJobPanel()
    {
    }

    public void ShowSupermarketEndLivePanel(Texture2D screenshotImage, Vector2 position, int coin, int viewer)
    {
        EndLive.ShowIntro(() =>
        {
            SupermarketLive.gameObject.SetActive(false);
            EndLive.ShowPanel(screenshotImage, position, coin, viewer);
        });
    }

    public void ShowSupermarketLivePanel(List<SupermarketItemSO> items)
    {
        SupermarketLive.ShowIntro(() =>
        {
            PayPanel.gameObject.SetActive(false);
            SupermarketLive.ShowPanel(items);
        });
    }

    public void ShowPayPanel(List<SupermarketItemSO> items)
    {
        PayPanel.ShowIntro(() =>
        {
            Supermarket.gameObject.SetActive(false);
            PayPanel.ShowPanel(items);
        });
    }

    public void SupermarketToHome()
    {
        PayPanel.gameObject.SetActive(false);
        SupermarketLive.gameObject.SetActive(false);
        Supermarket.gameObject.SetActive(false);
        EndLive.gameObject.SetActive(false);
    }

    public void ShowSupermarketPanel()
    {
        Supermarket.ShowIntro(() =>
        {
            Supermarket.ShowPanel();
        });
    }

    public void ShowFinishPanel(Texture2D screenshotImage, Vector2 position, int coin)
    {
        FinishedPanel.ShowPanel(screenshotImage, position, coin);
        GamePlayLive.ShowOuttro(null);
    }

    public void ShowMakeJellyPanel()
    {
        ShowTransition(() =>
        {
            PreCooking.ShowOuttro(null);
            MakeJelly.ShowIntro(null);
        });
    }

    public void ShowJellyDecorPanel(Dictionary<JellyStep, string> jellySteps)
    {
        ShowTransition(() =>
        {
            MakeJelly.ShowOuttro(null);
            JellyDecor.ShowIntro(null);
            JellyDecor.ShowPanel(jellySteps);
        });
    }

    public void ShowGamePlayLivePanel()
    {
        ShowTransition(() =>
        {
            Completed.ShowOuttro(null);
            GamePlayLive.ShowPanel();
            GamePlayLive.ShowIntro(null);
        });
    }

    public void ShowTransition(Action callOnSwap)
    {
        Transition.Transition(callOnSwap, null);
    }

    public void ShowCompletedPanel(GameObject item)
    {
        Completed.ShowCompletedPanel(item);
        Completed.ShowIntro(() =>
        {
            MakeJelly.gameObject.SetActive(false);
            //MakeGelato.gameObject.SetActive(false);
        });
    }

    public void ShowLevelUpPanel()
    {
        LevelUpPanel.gameObject.SetActive(true);
    }

    #endregion
}
