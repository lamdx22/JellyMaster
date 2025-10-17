using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO/GameSoundSO")]
public class GameSoundSO : ScriptableObject
{
    [Header("Background")]
    public AudioClip BG_Supermarket;
    public AudioClip BG_Home;
    public AudioClip BG_JellyLive;
    public AudioClip BG_PartimeJob;
    public AudioClip BG_MakeJelly;
    [Header("SFX")]
    public List<AudioClip> Sounds;
    public List<AudioClip> PetSounds;

    public AudioClip GetSound(string name)
    {
        return Sounds.Find(sound => sound.name == name);
    }

    public AudioClip GetPetSound(string name)
    {
        return PetSounds.Find(sound => sound.name == name);
    }
}
