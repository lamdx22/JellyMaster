using Spine.Unity;
using System.Collections.Generic;

public class MakeJellyUtils
{
    public static List<string> GetColorAnim(List<DecorItemSO> items)
    {
        List<string> skinNames = new List<string>();
        string mold = items.Find(item => item.ItemType.Equals(DecorType.Mold)).name;


        return null;
    }

    public static MukbangItemSO GetMukbangJellyItem(DecorItemSO mold, DecorItemSO color)
    {
        return MukbangItemData.GetItem($"{mold.name}-{color.name}");
    }

    public static void SetPourIdle(SkeletonGraphic skeleton, DecorItemSO mold, DecorItemSO color)
    {
        List<string> skinNames = new List<string>
        {
            $"{mold.name}/{mold.name}",
            $"juice/juice-{color.name}"
        };

        SpineUtils.SetSkins(skeleton, skinNames);
        skeleton.AnimationState.SetAnimation(0, "close", false);
    }

    public static void SetPour(SkeletonGraphic skeleton, DecorItemSO mold, DecorItemSO color, Spine.AnimationState.TrackEntryDelegate callback = null)
    {
        List<string> skinNames = new List<string>
        {
            $"{mold.name}/{mold.name}",
            $"color/{color.name}",
            $"{mold.name}/{mold.name}-{color.name}"
        };

        SpineUtils.SetSkins(skeleton, skinNames);
        if (callback != null)
        {
            var track = skeleton.AnimationState.SetAnimation(0, mold.name, false);
            track.TimeScale = 0.5f;
            track.Complete += callback;
        }
    }
}
