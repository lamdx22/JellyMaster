using Spine.Unity;
using TMPro;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class UserProfile : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _userNameTxt;
    [SerializeField] string _key;
    [SerializeField] TextMeshProUGUI _levelTxt;
    [SerializeField] LevelProcessCtrl _levelProcess;
    [SerializeField] Button _button;
    [SerializeField] SkeletonGraphic _skeletonAvt;

    private void Awake()
    {
        _levelProcess.Init(LevelUtils.GetLevelExp(LevelUtils.UserType));
        _button?.onClick.AddListener(() =>
        {
            //UIManager.Instance.SettingProfile.ShowPopup();
        });

        _levelProcess.MaxValue = LevelUtils.GetLevelExp(LevelUtils.UserType).Length;
    }

    private void OnEnable()
    {
        LoadProfile();
        TT.Observer.Instance.AddObserver(ObserverTopic.OnChangeName, OnChangeName);
    }

    private void OnDisable()
    {
        TT.Observer.Instance.RemoveObserver(ObserverTopic.OnChangeName, OnChangeName);
    }

    void OnChangeName(object data)
    {
        _userNameTxt.text = data as string;
    }

    public bool LoadProfile()
    {
        _userNameTxt.text = UserData.Instance.Info.UserName;

        int level = LevelUtils.GetLevel(LevelUtils.UserType, UserData.Instance.Info.Exp);
        var expRange = LevelUtils.GetRangeExp(LevelUtils.UserType, level);
        _levelProcess.Level = level;

        _levelProcess.MinValue = expRange.Item1;
        _levelProcess.MaxValue = expRange.Item2;

        _levelProcess.CurrentValue = UserData.Instance.Info.Exp;
        return true;
    }
}
