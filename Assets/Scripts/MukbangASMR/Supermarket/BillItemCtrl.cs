using TMPro;
using UnityEngine;

public class BillItemCtrl : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _itemName, _itemPrice;
    [SerializeField] float _timeScale = 0.3f, _scaleVal = 1.2f;

    private int _quantity = 0;

    public SupermarketItemSO SO { get; private set; }
    public int Quantity => _quantity;

    public void AddItem(SupermarketItemSO so)
    {
        if (SO == null)
        {
            SO = so;
        }

        var seq = LeanTween.sequence();

        seq.append(transform.LeanScale(Vector3.one * _scaleVal, _timeScale));
        seq.append(transform.LeanScale(Vector3.one, _timeScale));

        LeanTween.value(gameObject, so.Price * _quantity, so.Price * (_quantity + 1), _timeScale * 2f)
            .setOnUpdate((float val) =>
            {
                _itemPrice.text = ((int)(so.Price * _quantity)).ToString();
            });
        _quantity += 1;
        _itemName.text = $"{so.name} x{_quantity}";
    }

    public void ResetBillItem()
    {
        SO = null;
        _quantity = 0;
    }
}
