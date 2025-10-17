using UnityEngine;
using UnityEngine.UI;

public class IngredientSlot : MonoBehaviour
{
    [SerializeField] Image _icon;
    public IngredientSO Info { get; private set; }
    public bool Init(IngredientSO so)
    {
        this.Info = so;
        _icon.sprite = so.Icon;
        _icon.SetNativeSize();
        return true;
    }
}
