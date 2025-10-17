using Spine.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MakeJellyPanel : MonoBehaviour, IPanel
{
    [SerializeField] float _timeMoveJelly = 0.4f;
    [Header("References")]
    [SerializeField] FanCtrl _fan;
    [SerializeField] StepBarCtrl _stepBar;
    [SerializeField] ProcessCtrl _timeProcess;
    [SerializeField] GameObject _arrow, _infinity;
    [SerializeField] DecorItemSelectionLayout _decorSelection;
    [SerializeField] Button _doneBtn, _phoneBtn;
    [SerializeField] SkeletonGraphic _moldSelection;
    [SerializeField] UIAnim _bottom, _top;
    [SerializeField] DecorCtrl _jellyCtrl;
    [SerializeField] Button _moldTop;
    [SerializeField] AudioClip _soundBGM;
    [SerializeField] Image _blinkJar;

    int _count;

    #region Get Property
    public FanCtrl Fan => _fan;
    public StepBarCtrl StepBar => _stepBar;
    public ProcessCtrl TimeProcess => _timeProcess;
    public GameObject Arrow => _arrow;
    public GameObject Infinity => _infinity;
    public DecorItemSelectionLayout DecorSelection => _decorSelection;
    public Button DoneBtn => _doneBtn;
    public SkeletonGraphic MoldSelection => _moldSelection;
    public UIAnim Bottom => _bottom;
    public DecorCtrl Jelly => _jellyCtrl;
    public Button MoldTop => _moldTop;
    public List<DecorItemSO> DecorItems => _decorItems;
    public Image BlinkJar => _blinkJar;
    #endregion

    [SerializeField] int _startStep;
    IMakeItemStep[] _steps;
    int _curStep;

    List<DecorItemSO> _decorItems = new List<DecorItemSO>();
    UIAnimCtrl _uiAnimCtrl;

    private void Awake()
    {
        var uiAnims = GetComponentsInChildren<UIAnim>();
        _uiAnimCtrl = new UIAnimCtrl(uiAnims);
        _steps = GetComponents<IMakeItemStep>();
        _phoneBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.ViewerRequest.ShowPanel(DataCache.RequestInfo);
        });
    }

    private void OnEnable()
    {
        _fan.gameObject.SetActive(false);
        _timeProcess.gameObject.SetActive(false);
        _arrow.gameObject.SetActive(false);
        _infinity.gameObject.SetActive(false);
        _decorSelection.gameObject.SetActive(false);
        _doneBtn.gameObject.SetActive(false);
        _moldTop.gameObject.SetActive(false);
        _jellyCtrl.gameObject.SetActive(false);
        _blinkJar.gameObject.SetActive(false);

        DataCache.IsPlayMainGamePlay = true;
        _jellyCtrl.Clear();
        _jellyCtrl.ReloadItem();
        AudioManager.Instance.PlayBMG(_soundBGM);

        _decorItems = new List<DecorItemSO>();
        _decorItems.Add(DecorItemData.GetDecorItemByType(DecorType.Plate)[0]);
        _jellyCtrl.SetDecorItems(_decorItems);

        _stepBar.ResetBar();
        _curStep = _startStep;
        NextToStep(_curStep);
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

    public void MoveJellyTo(Vector2 toPos)
    {
        var jellyRectTrans = Jelly.GetComponent<RectTransform>();
        LeanTween.value(gameObject, jellyRectTrans.anchoredPosition, toPos, _timeMoveJelly)
            .setOnUpdate((Vector2 val) =>
            {
                jellyRectTrans.anchoredPosition = val;
            });
    }

    void OnCurrenStepDone()
    {
        if (_curStep + 1 >= _steps.Length)
        {
            _stepBar.SetStateStep(_curStep, StepState.Done);
            var mold = _decorItems.Find(item => item.ItemType == DecorType.Mold);
            var color = _decorItems.Find(item => item.ItemType == DecorType.Jellywater);
            DataCache.LiveItem = new Tuple<MukbangItemSO, List<DecorItemSO>>
                (MakeJellyUtils.GetMukbangJellyItem(mold, color), _decorItems);
            var itemObj = Instantiate(_jellyCtrl).gameObject;
            itemObj.transform.position = _jellyCtrl.transform.position;
            itemObj.transform.localScale = _jellyCtrl.transform.localScale;

            UIManager.Instance.ShowCompletedPanel(itemObj);
        }
        else
        {
            NextToStep(_curStep + 1);
        }
    }

    void NextToStep(int step)
    {
        _curStep = step;
        if (_curStep > 0)
        {
            _stepBar.SetStateStep(_curStep - 1, StepState.Done);
        }

        _stepBar.SetStateStep(_curStep, StepState.Process);
        _steps[_curStep].EnterStep(OnCurrenStepDone);
    }

    public void AddDecorItem(DecorItemSO item)
    {
        _decorItems.Add(item);
    }
}
