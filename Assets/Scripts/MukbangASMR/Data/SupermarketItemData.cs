using System.Collections.Generic;
using UnityEngine;

public class SupermarketItemData
{
    static List<SupermarketItemSO> _items = new List<SupermarketItemSO>();
    static SupermarketItemListSO _drinkItems;

    public static SupermarketItemSO GetItem(string name)
    {
        var findItem = _items.Find(item => item.name.Equals(name));
        if (findItem != null) return findItem;

        var item1 = Resources.Load<SupermarketItemSO>($"{PathUtils.SupermarketItemSO}{name}");
        if (item1 == null)
        {
            Debug.Log($"Can't find item: {name}");
            return null;
        }

        item1.Steps = new List<Sprite>();

        // load box
        string frameName = $"{PathUtils.SupermarketItem}{name}_{0}";
        Sprite frame = Resources.Load<Sprite>(frameName);
        if (frame != null) item1.Steps.Add(frame);
        // load steps
        int count = 1;
        while (true)
        {
            frameName = $"{PathUtils.SupermarketItem}{name}_{count}";
            frame = Resources.Load<Sprite>(frameName);
            if (frame == null)
            {
                break;
            }
            else
            {
                item1.Steps.Add(frame);
            }

            count++;
        }

        // load last frame
        frameName = $"{PathUtils.SupermarketItem}{name}_{99}";
        frame = Resources.Load<Sprite>(frameName);
        if (frame != null) item1.Steps.Add(frame);

        item1.Steps.Reverse();

        // load spoonful of food
        item1.SpoonfulOfFood = Resources.Load<Sprite>($"{PathUtils.SpoonfulOfFood}{item1.name}");

        _items.Add(item1);
        return item1;
    }

    public static void ClearData()
    {
        _items.Clear();
    }

    public static bool IsDrinkItem(SupermarketItemSO item)
    {
        if (_drinkItems == null) _drinkItems = Resources.Load<SupermarketItemListSO>("SO/DrinkItems");
        return _drinkItems.Items.Contains(item);
    }
}
