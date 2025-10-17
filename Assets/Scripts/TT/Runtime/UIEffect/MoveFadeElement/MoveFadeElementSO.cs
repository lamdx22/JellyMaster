using UnityEngine;

[CreateAssetMenu(menuName = "SO/UI/MoveFadeElement")]
public class MoveFadeElementSO : ScriptableObject
{
    [Header("Informations")]
    public float Duration = 1f;
    public bool Relative = true;
    [Range(0f, 1f)] public float TransTime = 1f;
    [Header("Fade")]
    public float FromFade = 0;
    public float ToFade = 1f;
    [Header("Position")]
    public bool UseX;
    public float FromX, ToX;
    [Space(10)]
    public bool UseY;
    public float FromY, ToY;
}
