using UnityEngine;

[CreateAssetMenu(menuName = "SO/UI/MoveFade")]
public class MoveFadeSO : ScriptableObject
{
    [Header("Informations")]
    public float Duration = 1f;
    public bool Relative = true;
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
