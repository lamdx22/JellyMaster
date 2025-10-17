using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IngredientSelectionLayout : MonoBehaviour
{
    [SerializeField] IngredientSlot _prefab;
    [SerializeField] Transform _holder;

    List<IngredientSlot> _items = new List<IngredientSlot>();

    Action<IngredientSO> callOnSelect;
    public bool Init(List<IngredientSO> ingredientSOs, Action<IngredientSO> onSelect)
    {
        callOnSelect = onSelect;
        _items.ForEach(item => item.gameObject.SetActive(false));
        for (int i = 0; i < ingredientSOs.Count; ++i)
        {
            var item = GetSlot(_prefab, _holder);
            item.Init(ingredientSOs[i]);
        }
        return true;
    }

    IngredientSlot GetSlot(IngredientSlot prefab, Transform holder)
    {
        for (int i = 0; i < _items.Count; ++i)
        {
            if (!_items[i].gameObject.activeSelf)
            {
                _items[i].gameObject.SetActive(true);
                return _items[i];
            }
        }

        var item = Instantiate(prefab, holder);
        item.GetComponent<Button>().onClick.AddListener(() =>
        {
            OnSelectItem(item);
        });
        _items.Add(item);

        return item;
    }

    void OnSelectItem(IngredientSlot item)
    {
        gameObject.SetActive(false);
        callOnSelect?.Invoke(item.Info);
    }
}
