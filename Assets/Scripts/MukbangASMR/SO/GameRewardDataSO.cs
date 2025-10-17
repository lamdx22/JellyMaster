using UnityEngine;

[CreateAssetMenu(menuName = "SO/GameReward")]
public class GameRewardDataSO : ScriptableObject
{
    [Header("Coin")]
    public int MakeJellyCoin;
    public int[] ViewerRequestCoins;
    public int[] DonateCoins;

    public int LiveSupermarketCoin;
    [Header("Exp")]
    public int ExpSubGamePlay;
    public int ExpGamePlay;
    public int ExpSupermarket;
    public int ExpPartimeJob;
}
