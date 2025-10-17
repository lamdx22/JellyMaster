using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DecorItemSlot : MonoBehaviour
{
    [SerializeField] Image _icon;
    [SerializeField] Image _adsIcon;
    [SerializeField] Image _highlight;
    [SerializeField] TextMeshProUGUI _priceTxt, _levelRequire;
    [SerializeField] Image _lockOverlay;
    [SerializeField] protected float _defaultOffset;

    public DecorItemSO Info { get; private set; }

    public virtual bool Init(DecorItemSO data, bool highlight = false)
    {
        this.Info = data;
        _icon.sprite = data.Icon;
        _icon.SetNativeSize();

        //_highlight.gameObject.SetActive(highlight);
        _adsIcon.gameObject.SetActive(false);
        _priceTxt.transform.parent.gameObject.SetActive(false);
        _lockOverlay.gameObject.SetActive(false);

        int exp = UserData.Instance.Info.Exp;
        int level = LevelUtils.GetLevel("User", exp);
        if (level < Info.LevelRequire)
        {
            _lockOverlay.gameObject.SetActive(true);
            _levelRequire.text = "Level " + Info.LevelRequire.ToString();
        }
        else
        {
            switch (Info.UnlockType)
            {
                case UnlockType.Coin:
                    TurnPriceTxt(!UserData.Instance.IsOwnedItem(data.name));
                    _priceTxt.text = Info.Price.ToString();
                    break;
                case UnlockType.Ads:
                    TurnAdsIcon(!UserData.Instance.IsOwnedItem(data.name));
                    break;
            }
        }

        _icon.GetComponent<ScaleByParent>().Fit(_defaultOffset);
        return true;
    }

    public bool EnoughLevel()
    {
        int exp = UserData.Instance.Info.Exp;
        int level = LevelUtils.GetLevel("User", exp);
        return level >= Info.LevelRequire;
    }

    public void TurnPriceTxt(bool val)
    {
        _priceTxt.transform.parent.gameObject.SetActive(val);
    }

    public void TurnAdsIcon(bool val)
    {
        _adsIcon.gameObject.SetActive(val);
    }
}
