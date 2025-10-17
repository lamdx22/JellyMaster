using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/DecorItemEmotion")]
public class DecorItemEmotionSO : ScriptableObject
{
    [SerializeField]
    [SerializedDictionary] public SerializedDictionary<DecorItemSO, EmotionType> Data;
}
