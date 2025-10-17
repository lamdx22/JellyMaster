using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    [SerializeField] float timeLoading;
    [SerializeField] Image imageLine;
    [SerializeField] Transform _strawberry;
    [SerializeField] RectTransform rectSon;
    [SerializeField] TextMeshProUGUI text;
    int indexTextLoading = 0;
    public static bool FIRST_OPEN_NEW
    {
        get
        {
            return !PlayerPrefs.HasKey("FIRST_OPEN_NEW");
        }
    }

    private void Start()
    {
        Loading();
    }

    public void Loading()
    {
        /*_logo.transform.localScale = Vector3.one;
        //AdsManager.Instance.wasPauseAppByAds = true;
        var entry = _logo.AnimationState.SetAnimation(0, "loading", false);
        entry.Complete += (TrackEntry e) =>
        {
            _logo.AnimationState.SetAnimation(0, "idle", true);
        };*/
        /*GlobalFieldUtils.OpenAdsHandle.OnCloseOrLoadFalseOpenAds(delegate
        {
            ActionDone();
        });*/

        imageLine.fillAmount = 0;
        LeanTween.value(0f, 1f, timeLoading)
            .setOnUpdate((float val) =>
        {
            imageLine.fillAmount = val;
            float w = imageLine.rectTransform.rect.width;
            _strawberry.LeanSetLocalPosX(w * val - w / 2f);
            indexTextLoading++;
            if (indexTextLoading == 90) indexTextLoading = 0;
            text.text = indexTextLoading < 30 ? "Loading." : (indexTextLoading < 60 ? "Loading.." : "Loading...");
        }).setOnComplete(LoadingDone);
        /*imageLine.DOFillAmount(1, timeLoading)
            .OnUpdate(delegate
            {
                rectSon.anchoredPosition = new Vector2((285.0f + 153.0f) * imageLine.fillAmount - 153.0f, rectSon.anchoredPosition.y);
            })
            .OnComplete(delegate
            {
                LoadingDone();
            });*/
    }

    public void LoadingDone()
    {
        gameObject.SetActive(false);
        //UIManager.Instance.Home.ShowIntro(null);
        /*if (ABTestManager.SHOW_OPEN_ADS && !PurchaseManager.Instance.RemoveAds)
        {
            if (!ABTestManager.SHOW_OPEN_ADS_FIRST_OPEN && FIRST_OPEN_NEW)
            {
                PlayerPrefs.SetString("FIRST_OPEN_NEW", "first_open");
                ActionDone();
                return;
            }
            GlobalFieldUtils.OpenAdsHandle.ShowAppOpenAd();
        }
        else
        {
            ActionDone();
        }*/
    }

    private void ActionDone()
    {
        /*if (GlobalFieldUtils.TIME_MAKE_UP_DONE < 1)
        {
            UIManager.Instance.BackToGamePlayFromLoading();
        }
        else
        {
            UIManager.Instance.BackToHomePanel();
        }

        JesuManager.Instance.StartCoroutine(Delay2sLoadBanner());
        AdsManager.Instance.WaitAndCanShowAdsResume();*/
    }

    IEnumerator Delay2sLoadBanner()
    {
        yield return new WaitForSeconds(2);
        Debug.Log("a");
        //AdsManager.Instance.ShowBanner();
    }
}
