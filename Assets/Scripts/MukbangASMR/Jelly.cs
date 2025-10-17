using System.Collections.Generic;
using UnityEngine;

public enum JellyStep { Color, Mold }

public class Jelly : MonoBehaviour
{
    public static string GetMold(Dictionary<JellyStep, string> jellySteps)
    {
        if (jellySteps == null || !jellySteps.ContainsKey(JellyStep.Mold))
        {
            Debug.LogWarning("return default jelly mold");
            return "mold1/mold1";
        }
        return $"{jellySteps[JellyStep.Mold]}/{jellySteps[JellyStep.Mold]}";
    }

    public static string GetSkin(Dictionary<JellyStep, string> jellySteps)
    {
        if (jellySteps == null || !jellySteps.ContainsKey(JellyStep.Color) || !jellySteps.ContainsKey(JellyStep.Mold))
        {
            Debug.LogWarning("return default jelly skin");
            return "mold1/mold1-red";
        }
        return $"{jellySteps[JellyStep.Mold]}/{jellySteps[JellyStep.Mold]}-{jellySteps[JellyStep.Color]}";
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
