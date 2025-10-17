using UnityEngine;

public enum UnlockType { Free, Coin, Ads }

[CreateAssetMenu(menuName = "SO/DecorItem")]
public class DecorItemSO : ScriptableObject
{
    public DecorType ItemType;
    public Sprite Icon;
    public Sprite ItemIMG;
    public int Price;
    public int LevelRequire;
    public UnlockType UnlockType;
}
