using Assets.SimpleLocalization.Scripts;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class UnlockModeCtrl : MonoBehaviour
{
    public const string FIRST_VISIT_SUPERMARKET_KEY = "VISIT_SUPERMARKET";
    public const string FIRST_VISIT_PARTIME_JOB_KEY = "VISIT_PARTIME_JOB";

    [SerializeField] int _supermarketRequireLv, _partimeJobRequireLv, _gachaRequireLv;
    [SerializeField] Button _supermarketBtn, _partimeJobBtn, _gachaBtn;
    [SerializeField] SkeletonGraphic _gacha;

    public int SupermarketRequireLv => _supermarketRequireLv;
    public int PartimeJobRequireLv => _partimeJobRequireLv;
    public int GachaRequireLv => _gachaRequireLv;

    private void Awake()
    {
        int userLv = LevelUtils.GetUserLevel();
        _supermarketBtn.GetComponent<GrayscaleImage>().SetState(true);
        _partimeJobBtn.GetComponent<GrayscaleImage>().SetState(true);
        _gacha.AnimationState.TimeScale = 0f;
        if (userLv >= _supermarketRequireLv)
        {
            UnlockSupermarket();
        }
        else
        {
            _supermarketBtn.onClick.AddListener(NoticeSupermarket);
        }

        if (userLv >= _partimeJobRequireLv)
        {
            UnlockPartimeJob();
        }
        else
        {
            _partimeJobBtn.onClick.AddListener(NoticePartimeJob);
        }

        if (userLv >= _gachaRequireLv)
        {
            UnlockGacha();
        }
        else
        {
            _gachaBtn.onClick.AddListener(NoticeGacha);
        }

        TT.Observer.Instance.AddObserver(ObserverTopic.OnLvUp, (object data) =>
        {
            int level = (int)data;
            if (level == _supermarketRequireLv)
            {
                UnlockSupermarket();
            }
            else if (level == _partimeJobRequireLv)
            {
                UnlockPartimeJob();
            }
            else if (level == _gachaRequireLv)
            {
                UnlockGacha();
            }
        });
    }

    public bool HasFirstVisitSupermarket()
    {
        return PlayerPrefs.HasKey(FIRST_VISIT_SUPERMARKET_KEY);
    }

    public bool HasFirstVisitPartimeJob()
    {
        return PlayerPrefs.HasKey(FIRST_VISIT_PARTIME_JOB_KEY);
    }

    void NoticeSupermarket()
    {
        string content = LocalizationManager.Localize("H.unlock");
        content = content.Replace("(1)", _supermarketRequireLv.ToString());
        content = content.Replace("(2)", LocalizationManager.Localize("H.supermarket"));
        UIManager.Instance.Notify.Show(content);
    }

    void NoticePartimeJob()
    {
        string content = LocalizationManager.Localize("H.unlock");
        content = content.Replace("(1)", _partimeJobRequireLv.ToString());
        content = content.Replace("(2)", LocalizationManager.Localize("Parttimejob"));
        UIManager.Instance.Notify.Show(content);
    }

    void NoticeGacha()
    {
        string content = LocalizationManager.Localize("H.unlock");
        content = content.Replace("(1)", _gachaRequireLv.ToString());
        content = content.Replace("(2)", LocalizationManager.Localize("G.gacha"));
        UIManager.Instance.Notify.Show(content);
    }

    void UnlockSupermarket()
    {
        _supermarketBtn.onClick.RemoveListener(NoticeSupermarket);
        _supermarketBtn.interactable = true;
        _supermarketBtn.GetComponent<GrayscaleImage>().SetState(false);
        _supermarketBtn.onClick.AddListener(() =>
        {
            if (!HasFirstVisitSupermarket())
                PlayerPrefs.SetInt(FIRST_VISIT_SUPERMARKET_KEY, 1);
            GameTimer.Instance.StartTimer();
            FirebaseTrackingEvent.LogLevelStart(UserData.Instance.Info.Coin);
            UIManager.Instance.ShowSupermarketPanel();
        });
    }

    void UnlockPartimeJob()
    {
        _partimeJobBtn.onClick.RemoveListener(NoticePartimeJob);
        _partimeJobBtn.interactable = true;
        _partimeJobBtn.GetComponent<GrayscaleImage>().SetState(false);
        _partimeJobBtn.onClick.AddListener(() =>
        {
            if (!HasFirstVisitPartimeJob())
                PlayerPrefs.SetInt(FIRST_VISIT_PARTIME_JOB_KEY, 1);
            GameTimer.Instance.StartTimer();
            FirebaseTrackingEvent.LogLevelStart(UserData.Instance.Info.Coin);
            UIManager.Instance.ShowPartimeJobPanel();
        });
    }

    void UnlockGacha()
    {
        _gachaBtn.onClick.RemoveListener(NoticeGacha);
        _gacha.AnimationState.TimeScale = 1f;
    }
}
