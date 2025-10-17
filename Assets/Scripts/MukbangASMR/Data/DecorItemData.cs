using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DecorItemData
{
    static Dictionary<DecorType, List<DecorItemSO>> _decorItems = new Dictionary<DecorType, List<DecorItemSO>>();

    public static void Clear()
    {
        _decorItems.Clear();
    }

    public static List<DecorItemSO> GetDecorItemByType(DecorType type)
    {
        if (!_decorItems.ContainsKey(type))
        {
            var items = Resources.LoadAll<DecorItemSO>(PathUtils.DecorItem + type);
            var icons = Resources.LoadAll<Sprite>(PathUtils.DecorIcon + type);
            var IMGs = Resources.LoadAll<Sprite>(PathUtils.DecorIMG + type);
            if (items != null)
            {
                // Auto link data
                for (int i = 0; i < items.Length; ++i)
                {
                    if (icons != null && icons.Length != 0)
                        items[i].Icon = icons[i];
                    if (IMGs != null && IMGs.Length != 0)
                    {
                        items[i].ItemIMG = IMGs[i];
                        if (icons == null || icons.Length == 0) items[i].Icon = IMGs[i];
                    }
                }

                /*if (icons != null && icons.Length != 0)
                {
                    for (int i = 0; i < icons.Length; ++i)
                    {
                        items[i].Icon = icons[i];
                    }
                }

                if (IMGs != null && IMGs.Length != 0)
                {
                    for (int i = 0; i < icons.Length; ++i)
                    {
                        items[i].ItemIMG = IMGs[i];
                    }
                }*/

                // Load order
                var order = Resources.Load<SortOrder>(PathUtils.SortOrder + type);
                if (order != null)
                    _decorItems.Add(type, order.Items);
                else
                    _decorItems.Add(type, items.ToList());
            }
            else
            {
                return null;
            }
        }
        return _decorItems[type];
    }

    public static List<DecorItemSO> GetDecorItemsByLevel(int level)
    {
        List<DecorItemSO> result = new List<DecorItemSO>();
        foreach (DecorType decorType in Enum.GetValues(typeof(DecorType)))
        {
            var items = DecorItemData.GetDecorItemByType(decorType).Where(item => item.LevelRequire == level);
            result.AddRange(items);
        }

        return result;
    }
}
