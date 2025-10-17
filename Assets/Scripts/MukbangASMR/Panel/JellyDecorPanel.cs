using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JellyDecorPanel : MonoBehaviour, IPanel
{
    [Header("UI")]
    [SerializeField] Button _missionBtn;
    [SerializeField] Button _nextBtn;
    [SerializeField] UIAnim _bottom, _top;
    [SerializeField] DecorItemSelectionLayout _decorationLayout;
    [Header("Mold Selection")]
    [SerializeField] Image _moldAttachment;
    [Header("Plate Selection")]
    [SerializeField] Image _plateAttachment;

    Dictionary<JellyStep, string> _jellySteps = new Dictionary<JellyStep, string>();

    UIAnimCtrl _uiAnimCtrl;

    private void Awake()
    {
        var uiAnims = GetComponentsInChildren<UIAnim>();
        _uiAnimCtrl = new UIAnimCtrl(uiAnims);
        _missionBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.MissionPopup.ShowPopup();
        });
    }

    private void OnEnable()
    {
        _moldAttachment.gameObject.SetActive(false);
        _plateAttachment.gameObject.SetActive(false);
        EnterSelectMold();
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

    public void ShowPanel(Dictionary<JellyStep, string> jellySteps)
    {
        gameObject.SetActive(true);
    }

    void EnterSelectMold()
    {
        _moldAttachment.gameObject.SetActive(true);
        _bottom.ShowIntro(null);
        _top.ShowIntro(null);

        List<DecorItemSO> molds = DecorItemData.GetDecorItemByType(DecorType.Mold);
        _decorationLayout.SetItems(molds, (DecorItemSO so) =>
        {
            _moldAttachment.gameObject.SetActive(true);
            _moldAttachment.sprite = so.ItemIMG;
            _moldAttachment.SetNativeSize();
            _jellySteps[JellyStep.Mold] = so.name;
        }, molds[0]);

        _nextBtn.onClick.AddListener(OnClickNextAtMold);
    }

    void ExitSelectMold()
    {
        _moldAttachment.gameObject.SetActive(false);
        _nextBtn.onClick.RemoveListener(OnClickNextAtMold);
    }

    void OnClickNextAtMold()
    {
        _bottom.ShowOuttro(null);
        _top.ShowOuttro(null);

        LeanTween.delayedCall(2.5f, () =>
        {
            UIManager.Instance.ShowTransition(() =>
            {
                ExitSelectMold();
                EnterSelectPlate();
            });
        });
    }

    void EnterSelectPlate()
    {
        _plateAttachment.gameObject.SetActive(true);
        _bottom.ShowIntro(null);
        _top.ShowIntro(null);
        List<DecorItemSO> plates = DecorItemData.GetDecorItemByType(DecorType.Plate);
        _decorationLayout.SetItems(plates, (DecorItemSO so) =>
        {
            _plateAttachment.gameObject.SetActive(true);
            _plateAttachment.sprite = so.ItemIMG;
            _plateAttachment.SetNativeSize();
            _jellySteps[JellyStep.Mold] = so.name;
        }, plates[0]);
        _nextBtn.onClick.AddListener(OnClickNextAtPlate);
    }

    void ExitSelectPlate()
    {
        _plateAttachment.gameObject.SetActive(false);
        _nextBtn.onClick.RemoveListener(OnClickNextAtPlate);
    }

    void OnClickNextAtPlate()
    {
        _bottom.ShowOuttro(null);
        _top.ShowOuttro(null);

        LeanTween.delayedCall(2.5f, () =>
        {
            UIManager.Instance.ShowTransition(() =>
            {
                ExitSelectPlate();
                //UIManager.Instance.ShowCompletedPanel();
            });
        });
    }
}
