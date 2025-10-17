using UnityEngine;
using System.Collections.Generic;

public class LeanAudio
{
    public class Options
    {
        public float frequencyRate = 44100f;
        public bool useSetData = false;
        public bool stream = false;
        public LeanAudioStream audioStream;
    }

    public static AudioClip createAudio(float[] audioArr, Options options = null)
    {
        if (options == null) options = new Options();

#if UNITY_WEBGL || UNITY_LUNA
        Debug.LogWarning("LeanAudio: Runtime audio generation disabled on this platform.");
        return null;
#else
        int lengthSamples = audioArr.Length;

        AudioClip audioClip = null;
        if (options.useSetData)
        {
            audioClip = AudioClip.Create("Generated Audio", lengthSamples, 1, (int)options.frequencyRate, false);
            audioClip.SetData(audioArr, 0);
        }
        else
        {
            options.audioStream = new LeanAudioStream(audioArr);
            audioClip = AudioClip.Create("Generated Audio", lengthSamples, 1, (int)options.frequencyRate, false,
                options.audioStream.OnAudioRead, options.audioStream.OnAudioSetPosition);
            options.audioStream.audioClip = audioClip;
        }

        return audioClip;
#endif
    }

    public static AudioSource playClipAt(AudioClip clip, Vector3 pos)
    {
#if UNITY_WEBGL || UNITY_LUNA
        Debug.LogWarning("LeanAudio.playClipAt disabled on this platform");
        return null;
#else
        if (clip == null)
        {
            Debug.LogWarning("LeanAudio.playClipAt called with null clip");
            return null;
        }

        GameObject tempGO = new GameObject("TempAudio");
        tempGO.transform.position = pos;
        AudioSource aSource = tempGO.AddComponent<AudioSource>();
        aSource.clip = clip;
        aSource.Play();
        Object.Destroy(tempGO, clip.length);
        return aSource;
#endif
    }
}

public class LeanAudioStream
{
    private float[] audioArr;
    public AudioClip audioClip;
    private int position = 0;

    public LeanAudioStream(float[] audioArr)
    {
        this.audioArr = audioArr;
    }

#if !(UNITY_WEBGL || UNITY_LUNA)
    public void OnAudioRead(float[] data)
    {
        int count = Mathf.Min(data.Length, audioArr.Length - position);
        for (int i = 0; i < count; i++)
        {
            data[i] = audioArr[position + i];
        }
        position += count;
    }

    public void OnAudioSetPosition(int newPosition)
    {
        position = newPosition;
    }
#endif
}
