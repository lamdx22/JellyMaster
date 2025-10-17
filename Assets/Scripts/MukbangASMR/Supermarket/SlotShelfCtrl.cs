using System.Collections.Generic;
using System.Linq;
using TMPro;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class SlotShelfCtrl : MonoBehaviour
{
    [SerializeField] List<Image> _viewItems;
    [SerializeField] TextMeshProUGUI _priceTxt;
    [SerializeField] SupermarketItemSO _itemSO;
    [SerializeField] BasketCtrl _basketCtrl;

    bool _canPick = true;

    public SupermarketItemSO Item => _itemSO;

    public bool CanPick
    {
        get
        {
            return _canPick;
        }
        set
        {
            _viewItems[0].gameObject.SetActive(value);
            _canPick = value;
        }
    }

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (!CanPick) return;
            Observer.Instance.NotifyWithData(ObserverTopic.OnPickItem, this);
        });
    }

    private void OnValidate()
    {
        Init(_itemSO);
    }

    public bool Init(SupermarketItemSO itemSO)
    {
        _itemSO = itemSO;
        //_viewItems = transform.Find("Views").GetComponentsInChildren<Image>().Reverse().ToList();
        var images = transform.Find("Views").GetComponentsInChildren<Image>().ToList();
        images.Reverse(); // <-- đây là List<T>.Reverse(), OK vì ta không cần trả về gì
        _viewItems = images;
        if (_itemSO != null)
        {
            _itemSO = SupermarketItemData.GetItem(_itemSO.name);
            _viewItems.ForEach(view =>
            {
                view.sprite = _itemSO.GetIcon();
                view.SetNativeSize();
                if (_priceTxt != null) _priceTxt.text = _itemSO.Price.ToString();
            });
        }
        return true;
    }

    public Image GetFirstView() => _viewItems[0];
}
