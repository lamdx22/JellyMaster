using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class SupermarketPanel : MonoBehaviour, IPanel
{
    [SerializeField] int _requireAmount = 3;
    [SerializeField] DoorCtrl _doorCtrl;
    [SerializeField] Button _tabBtn, _doneBtn, _xBtn, _leftArrowBtn, _rightArrowBtn;
    [SerializeField] List<RectTransform> _shelfs;
    [SerializeField] ScrollRect _scrollRect;
    [SerializeField] TextMeshProUGUI _totalTxt, _goodsNumTxt;
    [SerializeField] BasketCtrl _basketCtrl;
    [SerializeField] float _timeIncrPrice;
    [SerializeField] AlphaTweenAnim _alphaTweenAnim;
    [SerializeField] AudioClip _openSound;
    [SerializeField] AudioClip _bgm;
    [SerializeField] float _moveTime = 1.5f;
    [SerializeField] LeanTweenType _ease;

    int _curTotalPrice = 0;
    int _leanId;

    private void Awake()
    {
        //_tabBtn.onClick.AddListener(() =>
        //{
        //    _tabBtn.gameObject.SetActive(false);
        //    AudioManager.Instance.PlaySoundEffect(_openSound);
        //    _doorCtrl.OpenDoor(true);
        //});

        _doneBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.ShowPayPanel(_basketCtrl.Items);
        });

        _xBtn.onClick.AddListener(() =>
        {
            UIManager.Instance.AskPopup.ShowPopup(null, (bool result) =>
            {
                if (result)
                {
                    UIManager.Instance.SupermarketToHome();
                }
            });
        });

        _leftArrowBtn.onClick.AddListener(() =>
        {
            ScrollToLeftChild(_scrollRect, _shelfs);
        });

        _rightArrowBtn.onClick.AddListener(() =>
        {
            ScrollToRightChild(_scrollRect, _shelfs);
        });
    }

    private void OnEnable()
    {
        //_tabBtn.gameObject.SetActive(true);
        //_doorCtrl.gameObject.SetActive(true);
        _doneBtn.interactable = false;
        _scrollRect.gameObject.SetActive(false);
        _curTotalPrice = 0;
        _goodsNumTxt.text = $"0/{_basketCtrl.BasketSlots.Count}";
        AudioManager.Instance.PlayBMG(_bgm);
        Observer.Instance.AddObserver(ObserverTopic.OnPickItem, OnPickItem);
        Observer.Instance.AddObserver(ObserverTopic.OnTakeOut, OnTakeOut);

        ShowIntro(ShowPanel);
    }

    private void Update()
    {
        _leftArrowBtn.gameObject.SetActive(true);
        _rightArrowBtn.gameObject.SetActive(true);

        float curPosX = Mathf.Abs(_scrollRect.content.position.x);

        if (curPosX <= 5f)
        {
            _leftArrowBtn.gameObject.SetActive(false);
        }

        if (curPosX >= Mathf.Abs(_scrollRect.content.rect.width - Screen.safeArea.width - 5f))
        {
            _rightArrowBtn.gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        Observer.Instance.RemoveObserver(ObserverTopic.OnPickItem, OnPickItem);
        Observer.Instance.RemoveObserver(ObserverTopic.OnTakeOut, OnTakeOut);
    }

    void OnPickItem(object data)
    {
        var slot = data as SlotShelfCtrl;

        int totalPrice = _basketCtrl.Items.Sum(item => item.Price) + slot.Item.Price;

        if (totalPrice > UserData.Instance.Info.Coin)
        {
            //UIManager.Instance.NotEnoughMoney.ShowPopup();
        }
        else if (!_basketCtrl.PutInItem(slot, () =>
        {
            _doneBtn.interactable = _basketCtrl.PickNum >= _requireAmount;
            _goodsNumTxt.text = $"{_basketCtrl.Items.Count}/{_basketCtrl.BasketSlots.Count}";
            int oldPrice = _curTotalPrice;
            _curTotalPrice += slot.Item.Price;
            var seq = LeanTween.sequence();
            seq.append(_totalTxt.transform.LeanScale(Vector3.one * 1.1f, _timeIncrPrice / 2f));
            seq.append(_totalTxt.transform.LeanScale(Vector3.one, _timeIncrPrice / 2f));

            LeanTween.value(gameObject, oldPrice, _curTotalPrice, 0.5f).setOnUpdate((float val) =>
            {
                _totalTxt.text = ((int)val).ToString();
            });
        }))
        {
            UIManager.Instance.Notify.Show("Cart full");
        }
    }

    void OnTakeOut(object data)
    {
        _doneBtn.interactable = _basketCtrl.PickNum >= _requireAmount;
        _goodsNumTxt.text = $"{_basketCtrl.Items.Count}/{_basketCtrl.BasketSlots.Count}";

        int oldPrice = _curTotalPrice;
        _curTotalPrice = _basketCtrl.Items.Sum(it => it.Price);
        var seq = LeanTween.sequence();
        seq.append(_totalTxt.transform.LeanScale(Vector3.one * 1.1f, _timeIncrPrice / 2f));
        seq.append(_totalTxt.transform.LeanScale(Vector3.one, _timeIncrPrice / 2f));

        LeanTween.value(gameObject, oldPrice, _curTotalPrice, _timeIncrPrice).setOnUpdate((float val) =>
        {
            _totalTxt.text = ((int)val).ToString();
        });
    }

    public void ShowPanel()
    {
        _scrollRect.content.anchoredPosition = Vector3.zero;
        _scrollRect.gameObject.SetActive(true);
    }

    public void ShowIntro(Action onCompleted)
    {
        gameObject.SetActive(true);
        //_doorCtrl.CloseDoor(false);
        _alphaTweenAnim.PlayAnim();
        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, onCompleted);
    }

    public void ShowOuttro(Action onCompleted)
    {
        _alphaTweenAnim.PlayAnim();
        LeanTween.delayedCall(gameObject, _alphaTweenAnim.Duration, onCompleted);
    }

    public void ScrollToLeftChild(ScrollRect scrollRect, List<RectTransform> children)
    {
        RectTransform content = scrollRect.content;

        float currentX = content.anchoredPosition.x;

        RectTransform closestLeftChild = null;
        float closestDistance = Mathf.Infinity;

        foreach (RectTransform child in children)
        {
            if (child.anchoredPosition.x < -currentX)
            {
                float distance = Mathf.Abs(currentX + child.anchoredPosition.x);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestLeftChild = child;
                }
            }
        }

        if (closestLeftChild != null)
        {
            Vector2 newAnchoredPosition = content.anchoredPosition;
            newAnchoredPosition.x = -closestLeftChild.anchoredPosition.x;
            LeanTween.cancel(_leanId);
            _leanId = LeanTween.value(gameObject, content.anchoredPosition, newAnchoredPosition, _moveTime)
                .setOnUpdate((Vector2 val) =>
            {
                content.anchoredPosition = val;
            })
                .setEase(_ease).id;
        }
    }

    public void ScrollToRightChild(ScrollRect scrollRect, List<RectTransform> children)
    {
        RectTransform content = scrollRect.content;

        float currentX = content.anchoredPosition.x;

        RectTransform closestRightChild = null;
        float closestDistance = Mathf.Infinity;

        foreach (RectTransform child in children)
        {
            if (child.anchoredPosition.x > -currentX)
            {
                float distance = Mathf.Abs(child.anchoredPosition.x + currentX);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestRightChild = child;
                }
            }
        }

        if (closestRightChild != null)
        {
            Vector2 newAnchoredPosition = content.anchoredPosition;
            newAnchoredPosition.x = -closestRightChild.anchoredPosition.x;
            LeanTween.cancel(_leanId);
            _leanId = LeanTween.value(gameObject, content.anchoredPosition, newAnchoredPosition, _moveTime)
                .setOnUpdate((Vector2 val) =>
                {
                    content.anchoredPosition = val;
                })
                .setEase(_ease).id;
        }
    }
}
