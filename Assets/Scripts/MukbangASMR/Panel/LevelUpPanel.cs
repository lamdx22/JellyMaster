using Assets.SimpleLocalization.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpPanel : Popup
{
    [SerializeField] RectTransform _holder;
    [SerializeField] TextMeshProUGUI _levelTxt, _newUnlockTxt;
    [SerializeField] GameObject _slotPrefab;

    private void OnEnable()
    {
        int exp = UserData.Instance.Info.Exp;
        int level = LevelUtils.GetLevel("User", exp);
        while (_holder.childCount > 0)
            DestroyImmediate(_holder.GetChild(0).gameObject);

        _levelTxt.text = LocalizationManager.Localize("level") + " " + level.ToString();

        var items = DecorItemData.GetDecorItemsByLevel(level);
        _newUnlockTxt.gameObject.SetActive(items != null && items.Count > 0);
        _holder.gameObject.SetActive(items != null && items.Count > 0);

        foreach (var item in items)
        {
            var slot = Instantiate(_slotPrefab, _holder);
            slot.gameObject.SetActive(true);
            var icon = slot.transform.GetChild(0).GetComponent<Image>();
            icon.sprite = item.Icon;
            icon.SetNativeSize();
            icon.GetComponent<ScaleByParent>().Fit(0.75f);
        }
    }
}
