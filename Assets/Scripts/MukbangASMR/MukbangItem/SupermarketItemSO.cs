using System.Linq;
using UnityEngine;

public enum SoundType
{
    Non, Noodle, Canndy, Snack, Rice, Drink, Chew, Bingsu, Jelly
}

[CreateAssetMenu(menuName = "SO/SupermarketItem")]
public class SupermarketItemSO : MukbangItemSO
{
    [HideInInspector] public Sprite SpoonfulOfFood;
    public Sprite Tool;
    public int Price;
    public int BonusPercent;

    public Sprite GetIcon() => Steps.Last();
    public bool HasLastFrame()
    {
        return Steps.First().name.Contains("_99");
    }

    public bool HasBox()
    {
        return Steps.Last().name.Contains("_0");
    }
}
