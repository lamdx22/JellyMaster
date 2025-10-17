using System.Collections.Generic;
using UnityEngine;

public enum EmotionType { None, Spicefire, Disgurt, Happyface, Sourface, Coldface }

[CreateAssetMenu(menuName = "SO/MukbangItem")]
public class MukbangItemSO : ScriptableObject
{
    public EmotionType Emotion;
    public SoundType EatSound = SoundType.Non;
    [HideInInspector] public List<Sprite> Steps;
}
