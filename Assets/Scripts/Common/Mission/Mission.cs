using UnityEngine;

public enum MissionType { Fruit, Color, Mold }

[CreateAssetMenu(menuName = "SO/MukbangMission")]
public class Mission : ScriptableObject
{
    public MissionType Type;
    public string Description;
    public int CoinReward;
    public int ExpReward;
    public int RequireAmount;
    public string[] RequireItems;
}
