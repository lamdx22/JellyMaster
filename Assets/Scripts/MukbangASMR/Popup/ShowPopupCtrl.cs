using UnityEngine;

public class ShowPopupCtrl : MonoBehaviour
{
    const string FRIST_SHOW_SUPERMARKET = "FRIST_OPEN_SUPERMARKET";
    const string FRIST_SHOW_PARTIME_JOB = "FRIST_OPEN_PARTIME_JOB";
    const string FRIST_SHOW_DAILY_LOGIN = "FRIST_OPEN_DAILY_LOGIN";

    UnlockModeCtrl _unlockModeCtrl;

    private void OnEnable()
    {
        int userLv = LevelUtils.GetUserLevel();
        if (userLv == _unlockModeCtrl.SupermarketRequireLv
            && !PlayerPrefs.HasKey(FRIST_SHOW_SUPERMARKET))
        {
            PlayerPrefs.SetInt(FRIST_SHOW_SUPERMARKET, 1);
            UIManager.Instance.SpecialPopup
                .ShowSpecialPopup(SpecialPopupType.UnlockSpermarket, (bool result) =>
                {
                    if (result)
                    {
                        FirebaseTrackingEvent.LogLevelStart(UserData.Instance.Info.Coin);
                        GameTimer.Instance.StartTimer();
                        UIManager.Instance.ShowSupermarketPanel();
                    }
                    else
                    {
                        PlayerPrefs.SetInt(FRIST_SHOW_DAILY_LOGIN, 1);
                    }
                });
        }
        else if (userLv >= _unlockModeCtrl.SupermarketRequireLv
            && !PlayerPrefs.HasKey(FRIST_SHOW_DAILY_LOGIN))
        {
            PlayerPrefs.SetInt(FRIST_SHOW_DAILY_LOGIN, 1);
        }
        else if (userLv >= _unlockModeCtrl.PartimeJobRequireLv
            && !PlayerPrefs.HasKey(FRIST_SHOW_PARTIME_JOB))
        {
            PlayerPrefs.SetInt(FRIST_SHOW_PARTIME_JOB, 1);
            UIManager.Instance.SpecialPopup
                .ShowSpecialPopup(SpecialPopupType.UnlockPartimeJob, (bool result) =>
                {
                    if (result)
                    {
                        FirebaseTrackingEvent.LogLevelStart(UserData.Instance.Info.Coin);
                        GameTimer.Instance.StartTimer();
                        UIManager.Instance.ShowPartimeJobPanel();
                    }
                });
        }
    }
}
