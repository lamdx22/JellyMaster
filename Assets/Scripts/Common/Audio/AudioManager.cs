using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : SingletonDontDestroy<AudioManager>
{
    public const string KEY_MUSIC = "MUSIC";
    public const string KEY_SOUND = "SOUND";
    public const string KEY_VIBRATION = "VIBRATION";
    public AudioMixer audioMixer;

    [SerializeField] AudioSource audioMain;
    [SerializeField] AudioSource audioGamePlay;
    [SerializeField] AudioSource audioSoundEffect;
    [SerializeField] AudioSource audioSoundEffectLoop;
    [SerializeField] AudioSource audioClick;

    [SerializeField] AudioSource audioSourceDrink;
    [SerializeField] AudioSource audioSourceShakeDrink;

    bool isPlayingMainMusic;

    protected virtual void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (!PlayerPrefs.HasKey(KEY_MUSIC))
        {
            SetMusicVolumn(1f);
        }
        else
        {
            var v = GetMusicVolumn();
            SetMusicVolumn(v);
        }

        if (!PlayerPrefs.HasKey(KEY_SOUND))
        {
            SetSoundVolumn(1f);
        }
        else
        {
            var v = GetSoundVolumn();
            SetSoundVolumn(v);
        }
    }

    public void PlaySoundEffect(AudioClip _audio)
    {
        audioSoundEffect.PlayOneShot(_audio);
    }

    public void SetMusic(float volume)
    {
        SetStatusAudio("Music", volume);
    }

    public void SetSound(float volume)
    {
        SetStatusAudio("Sound", volume);
    }

    private void SetStatusAudio(string nameAudio, float volume)
    {
        audioMixer.SetFloat(nameAudio, Mathf.Log10(Mathf.Clamp(volume, 0.00000001f, 1)) * 20);
    }

    public void PlayMusicMain()
    {
        if (!isPlayingMainMusic)
        {
            audioMain.Play();
            isPlayingMainMusic = true;
        }
        audioGamePlay.Stop();
    }

    public void PlayMusicGamePlay()
    {
        audioGamePlay.Play();
        audioMain.Stop();
        isPlayingMainMusic = false;
    }

    public void PlayBMG(AudioClip sound)
    {
        audioMain.Stop();
        audioMain.clip = sound;
        audioMain.Play();
    }

    public void PlaySoundLoop(AudioClip sound)
    {
        audioSoundEffectLoop.clip = sound;
        audioSoundEffectLoop.Play();
    }

    public void StopSoundLoop()
    {
        audioSoundEffectLoop.Stop();
    }

    public void SetMusicVolumn(float volume)
    {
        PlayerPrefs.SetFloat(KEY_MUSIC, volume);
        PlayerPrefs.Save();
        SetMusic(GetMusicVolumn());
    }

    public void SetAudioGamePlay(AudioClip audioClip)
    {
        audioGamePlay.clip = audioClip;
    }

    public void SetSoundVolumn(float volume)
    {
        PlayerPrefs.SetFloat(KEY_SOUND, volume);
        PlayerPrefs.Save();
        SetSound(GetSoundVolumn());
    }

    public float GetMusicVolumn()
    {
        return PlayerPrefs.GetFloat(KEY_MUSIC);
    }

    public float GetSoundVolumn()
    {
        return PlayerPrefs.GetFloat(KEY_SOUND);
    }

    public bool CheckOnVibration()
    {
        return !PlayerPrefs.HasKey(KEY_VIBRATION);
    }

    public void SetVibration(bool _on)
    {
        if (_on)
        {
            PlayerPrefs.DeleteKey(KEY_VIBRATION);
        }
        else
        {
            PlayerPrefs.SetInt(KEY_VIBRATION, 1);
        }
    }

    public void PlayVibrate()
    {
        if (!CheckOnVibration()) return;

        //Handheld.Vibrate();
    }

    public void PlayAudioClick()
    {
        audioClick.Play();
    }

    bool canPlayDrinkSource = true;
    public void PlayAudioDrink(AudioClip _audio)
    {
        if (canPlayDrinkSource)
        {
            canPlayDrinkSource = false;
            audioSourceDrink.PlayOneShot(_audio);
            StartCoroutine(CountDownSourceDrink());
        }
    }

    IEnumerator CountDownSourceDrink()
    {
        yield return new WaitForSeconds(1.5f);
        canPlayDrinkSource = true;
    }

    public void OnShakeDrinkSource(AudioClip _shakeDrink)
    {
        audioSourceShakeDrink.mute = false;
        audioSourceShakeDrink.PlayOneShot(_shakeDrink);
    }

    public void OffShakeDrinkSource()
    {
        audioSourceShakeDrink.mute = true;
    }
}
