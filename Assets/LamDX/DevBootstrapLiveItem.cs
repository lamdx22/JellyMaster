using System;
using System.Collections.Generic;
using UnityEngine;

public static class DevBootstrapLiveItem
{
    // Run before scene load so other startup code finds DataCache.LiveItem
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        if (DataCache.LiveItem != null) return;

        try
        {
            var plates = DecorItemData.GetDecorItemByType(DecorType.Plate);
            var molds = DecorItemData.GetDecorItemByType(DecorType.Mold);
            var colors = DecorItemData.GetDecorItemByType(DecorType.Jellywater);
            var topping1s = DecorItemData.GetDecorItemByType(DecorType.Topping1);

            if (plates == null || molds == null || colors == null || plates.Count == 0 || molds.Count == 0 || colors.Count == 0)
            {
                Debug.LogWarning("DevBootstrapLiveItem: missing decor data -> cannot set DataCache.LiveItem");
                return;
            }

            var plate = plates[0];
            var mold = molds[1];
            var color = colors[0];
            var decorList = new List<DecorItemSO> { plate, color, mold };
            if (topping1s != null && topping1s.Count > 0) decorList.Add(topping1s[1]);

            var mukbang = MakeJellyUtils.GetMukbangJellyItem(mold, color);
            if (mukbang == null)
            {
                Debug.LogWarning("DevBootstrapLiveItem: MakeJellyUtils.GetMukbangJellyItem returned null");
                return;
            }

            DataCache.LiveItem = Tuple.Create(mukbang, decorList);
            Debug.Log($"DevBootstrapLiveItem: DataCache.LiveItem set -> {mukbang.name} with {decorList.Count} decor items");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"DevBootstrapLiveItem: exception while setting LiveItem: {ex.Message}");
        }
    }
}