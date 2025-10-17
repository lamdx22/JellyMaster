using UnityEngine;

[CreateAssetMenu(menuName = "SO/TextMaterial")]
public class TextMaterialSO : ScriptableObject
{
    public Color32 OutlineColor;
    public float OutlineThickness;
    public float FaceDilate;
}
