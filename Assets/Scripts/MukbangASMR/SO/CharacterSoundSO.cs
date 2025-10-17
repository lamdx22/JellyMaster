using AYellowpaper.SerializedCollections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/CharacterSound")]
public class CharacterSoundSO : ScriptableObject
{
    //[SerializeField][SerializedDictionary] SerializedDictionary<SoundType, AudioClip> EatSounds;
    //[SerializeField][SerializedDictionary] SerializedDictionary<EmotionType, AudioClip> EmotionSounds;

    [System.Serializable]
    struct EatSound
    {
        public SoundType soundType;
        public AudioClip audioClip;
    }

    [System.Serializable]
    struct EmotionSound
    {
        public EmotionType emotionType;
        public AudioClip audioClip;
    }

    [SerializeField] List<EatSound> EatSounds;
    [SerializeField] List<EmotionSound> EmotionSounds;

    public AudioClip GetEatSound(SoundType type)
    {
        if (type == SoundType.Non) { return null; }
        return EatSounds.Find(i => i.soundType == type).audioClip;
    }

    public AudioClip GetEmotionSound(EmotionType type)
    {
        return EmotionSounds.Find(i => i.emotionType == type).audioClip;
    }
}
