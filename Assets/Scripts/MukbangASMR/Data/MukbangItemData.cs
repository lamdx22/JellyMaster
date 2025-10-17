using System.Collections.Generic;
using UnityEngine;

public class MukbangItemData : MonoBehaviour
{
    static List<MukbangItemSO> _items = new List<MukbangItemSO>();
    public static MukbangItemSO GetItem(string name)
    {
        var findItem = _items.Find(item => item.name.Equals(name));
        if (findItem != null) return findItem;

        var item1 = Resources.Load<MukbangItemSO>($"{PathUtils.MukbangItemSO}{name}");
        if (item1 == null)
        {
            Debug.Log($"Can't find item: {name}");
            return null;
        }

        // load steps
        item1.Steps = new List<Sprite>();
        int count = 1;
        while (true)
        {
            string frameName = $"{PathUtils.MukbangItem}{name}_{count}";
            Sprite frame = Resources.Load<Sprite>(frameName);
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
        item1.Steps.Reverse();

        _items.Add(item1);
        return item1;
    }

    public static MukbangItemSO GetItem(DecorItemSO mold, DecorItemSO color)
    {
        string name = $"{mold.name}-{color.name}";
        return GetItem(name);
    }

    public static void ClearData()
    {
        _items.Clear();
    }
}
