/*using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RateUsController : MonoBehaviour
{
    public const string RATE_US_KEY = "RATE_US_KEY";

    [SerializeField] Transform _starHolder;
    [SerializeField] Sprite _starOn, _starOff;
    [SerializeField] Button _rateUsBtn, _noBtn;
    string _url = "market://details?id=com.ChampionGame.FashionStarIdolDressup";
    PopupController _popupController;
    List<Button> _stars = new List<Button>();

    public PopupController Popup
    {
        get
        {
            if (_popupController == null)
                _popupController = GetComponent<PopupController>();
            return _popupController;
        }
    }

    int _rateStar;
    public int RateStar => _rateStar;
    public bool ShowCupPopup = false;

    private void Awake()
    {
        _popupController = GetComponent<PopupController>();
        _rateUsBtn.onClick.AddListener(RateUs);
        _stars = _starHolder.GetComponentsInChildren<Button>().ToList();
        _popupController.OnTriggerEvent += OnTriggerEvent;
    }

    private void OnEnable()
    {
        _stars.ForEach(star => star.image.sprite = _starOn);
    }

    void OnSelectStar(int index)
    {
        _rateStar = index + 1;
        for (int i = 0; i < _stars.Count; i++)
        {
            _stars[i].image.sprite = (i <= index) ? _starOn : _starOff;
        }
    }

    void RateUs()
    {
        AdsManager.Instance.WaitAndCanShowAdsResume();
        *//*if(_rateStar >= 4) *//*
        Application.OpenURL(_url);
        PlayerPrefs.SetInt(RATE_US_KEY, 0);
        PlayerPrefs.Save();

        _popupController?.HidePopup();
        Debug.Log($"Rate {_rateStar} stars!");
    }

    void OnTriggerEvent(string evName)
    {
        if (!evName.Equals("HideComplete")) return;
        *//*if (ShowCupPopup)
        {
            ShowCupPopup = false;
            UIManager.Instance.CupPopup.GetComponent<PopupController>().ShowPopup();
        }*//*
    }
}
*/