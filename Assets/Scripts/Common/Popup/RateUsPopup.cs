using UnityEngine;
using UnityEngine.UI;

public class RateUsPopup : Popup
{
    public const string RATE_US_KEY = "RATE_US_KEY";

    [SerializeField] Button _rateUsBtn, _noBtn;
    string _url = "market://details?id=com.fc.p.cp.jelly.mukbang.asmr.live.diy";

    protected override void Awake()
    {
        base.Awake();
        _rateUsBtn.onClick.AddListener(RateUs);
        _noBtn.onClick.AddListener(() => { HidePopup(null); });
    }

    void RateUs()
    {
        Application.OpenURL(_url);
        PlayerPrefs.SetInt(RATE_US_KEY, 0);
        PlayerPrefs.Save();
    }
}
