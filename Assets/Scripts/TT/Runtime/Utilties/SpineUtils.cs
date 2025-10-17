using Spine;
using Spine.Unity;
using System.Collections.Generic;

public class SpineUtils
{
    public static void SetSkins(SkeletonGraphic skeleton, List<string> skinNames)
    {
        Skin newSkin = new Skin("new-skin");

        skinNames?.ForEach(skinName => { newSkin.AddSkin(skeleton.SkeletonData.FindSkin(skinName)); });
        skeleton.Skeleton.SetSkin(newSkin);
        skeleton.Skeleton.SetSlotsToSetupPose();
        skeleton.AnimationState.Apply(skeleton.Skeleton);
    }
}
