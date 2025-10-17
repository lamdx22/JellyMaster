using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PayScreen { Scan, Bill, Thank }

public class PayMachineCtrl : MonoBehaviour
{
    [SerializeField] ImageState _scan;
    [SerializeField] Image _scanEffect;
    [SerializeField] Button _doneBtn;
    [SerializeField] AudioClip _doneSound;
    [SerializeField] GameObject _handObj;
    [SerializeField] TransformTweenAnim _direct;
    [SerializeField] BillItemCtrl[] _billItems;
    [SerializeField] ScanItem[] _scanItems;
    [SerializeField] TextMeshProUGUI _totalTxt;
    //[SerializeField][SerializedDictionary] SerializedDictionary<PayScreen, GameObject> _screens;
    [SerializeField] List<GameObject> _screens;

    public ImageState Scan => _scan;
    public Image ScaneEffect => _scanEffect;
    public TransformTweenAnim Direct => _direct;
    public Button DoneBtn => _doneBtn;

    Dictionary<SupermarketItemSO, int> _itemBill = new Dictionary<SupermarketItemSO, int>();
    PayScreen _curScreen;

    int _countScan = 0;

    public PayScreen CurScreen
    {
        get { return _curScreen; }
        set
        {
            _curScreen = value;
            foreach (var screen in _screens) { screen.SetActive(false); }
            _screens[(int)_curScreen].SetActive(true);
            if (value == PayScreen.Thank) AudioManager.Instance.PlaySoundEffect(_doneSound);
        }
    }

    private void OnEnable()
    {
        CurScreen = PayScreen.Scan;
        _itemBill = new Dictionary<SupermarketItemSO, int>();
        for (int i = 0; i < _scanItems.Length; i++)
        {
            _scanItems[i].IsScan = false;
            _scanItems[i].gameObject.SetActive(false);
        }
        for (int i = 0; i < _billItems.Length; i++)
        {
            _billItems[i].ResetBillItem();
            _billItems[i].gameObject.SetActive(false);
        }
    }

    public void SetItems(List<SupermarketItemSO> items)
    {
        _countScan = items.Count;
        for (int i = 0; i < items.Count && i < _scanItems.Length; ++i)
        {
            _scanItems[i].Init(items[i]);
        }

        LeanTween.delayedCall(0.4f, () =>
        {
            _handObj.SetActive(true);
            _handObj.transform.position = _scanItems[items.Count - 1].transform.position;
        });
    }

    public bool IsScanAll()
    {
        return _countScan == 0;
    }

    public void PrintItem(SupermarketItemSO item1)
    {
        _countScan--;
        if (!_itemBill.ContainsKey(item1))
        {
            _itemBill.Add(item1, 0);
        }

        var billItem = GetBillItem(item1);
        billItem.gameObject.SetActive(true);
        billItem.AddItem(item1);

        _totalTxt.text = _billItems
            .Where(item => item.SO != null)
            .Sum(item => item.SO.Price * item.Quantity)
            .ToString();
    }

    BillItemCtrl GetBillItem(SupermarketItemSO item1)
    {
        for (int i = 0; i < _billItems.Length; i++)
        {
            if (_billItems[i].SO == item1) return _billItems[i];
        }

        for (int i = 0; i < _billItems.Length; i++)
        {
            if (!_billItems[i].gameObject.activeSelf) return _billItems[i];
        }

        return null;
    }
}
