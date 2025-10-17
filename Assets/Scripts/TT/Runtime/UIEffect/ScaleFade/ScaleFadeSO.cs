using UnityEngine;

[CreateAssetMenu(menuName = "SO/UI/ScaleFade")]
public class ScaleFadeSO : ScriptableObject
{
    [Header("Informations")]
    public float Duration = 1f;
    public bool Relative = true;
    [Header("Fade")]
    public float FromFade = 0;
    public float ToFade = 1f;
    [Header("Scale")]
    public Vector3 FromScale;
    public Vector3 ToScale;
}
