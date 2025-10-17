/*using System.Collections;
using System.Collections.Generic;
using TMPro;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPanel : TTMonoBehaviour
{
    [SerializeField] Image imageLine;
    [SerializeField] RectTransform _grow;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] List<GameObject> _openObjs;
    [SerializeField] EffectController _effectCtrl;
    [SerializeField] List<GameObject> _enableLoading;

    int indexTextLoading = 0;
    public static bool FIRST_OPEN_NEW
    {
        get
        {
            return !PlayerPrefs.HasKey("FIRST_OPEN_NEW");
        }
    }
    public static bool loaddingDone = false;

    private void Start()
    {
        Loading();
        *//*UIManager.Instance.AlbumPanel.LoadImpliciteOnLoading();
        UIManager.Instance.IdlePanel.LoadIdleCharacter();*//*
    }

    public void Loading()
    {
        AdsManager.Instance.wasPauseAppByAds = true;
        AppOpenAdHandle.Instance.OnCloseOrLoadFalseOpenAds(delegate
        {
            ActionDone();
        });

        foreach (var obj in _enableLoading)
        {
            obj.gameObject.SetActive(true);
        }

        imageLine.fillAmount = 0;

        this.UpdateValue(0, 1f, (float val) =>
        {
            indexTextLoading++;
            if (indexTextLoading == 90) indexTextLoading = 0;
            text.text = indexTextLoading < 30 ? "Loading." : (indexTextLoading < 60 ? "Loading.." : "Loading...");
            imageLine.fillAmount = val;
            Vector3 newGrowPos = _grow.anchoredPosition;
            newGrowPos.x = imageLine.rectTransform.rect.width * val;
            _grow.anchoredPosition = newGrowPos;
        }, LoadingDone);
        *//*imageLine.DOFillAmount(1, timeLoading)
            .OnUpdate(delegate
            {
                indexTextLoading++;
                if (indexTextLoading == 90) indexTextLoading = 0;
                text.text = indexTextLoading < 30 ? "Loading." : (indexTextLoading < 60 ? "Loading.." : "Loading...");
                //rectSon.anchoredPosition = new Vector2((285.0f + 153.0f) * imageLine.fillAmount - 153.0f, rectSon.anchoredPosition.y);
            })
            .OnComplete(delegate
            {
                LoadingDone();
            });*//*
    }

    void LoadingDone()
    {
        if (AppOpenAdHandle.SHOW_OPEN_ADS && !PurchaseManager.Instance.RemoveAds)
        {
            if (!AppOpenAdHandle.SHOW_OPEN_ADS_FIRST_OPEN && FIRST_OPEN_NEW)
            {
                PlayerPrefs.SetString("FIRST_OPEN_NEW", "first_open");
                ActionDone();
                return;
            }
            AppOpenAdHandle.Instance.ShowAppOpenAd();
        }
        else
        {
            ActionDone();
        }
    }

    private void ActionDone()
    {
        foreach (var obj in _enableLoading)
        {
            obj.gameObject.SetActive(false);
        }

        gameObject.SetActive(false);

        _openObjs.ForEach(obj =>
        {
            if (obj.TryGetComponent<TransitionElementCtrl>(out var transition))
            {
                transition.TransitionIn();
            }
            else
            {
                obj.gameObject.SetActive(true);
            }
        });


        GameManager.Instance.StartCoroutine(Delay2sLoadBanner());
        AdsManager.Instance.WaitAndCanShowAdsResume();
    }

    IEnumerator Delay2sLoadBanner()
    {
        yield return new WaitForSeconds(2);
        AdsManager.Instance.ShowBanner();
        loaddingDone = true;
    }
}
*/