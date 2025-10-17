using UnityEngine;

public enum IngredientType { WaterColor, Sugar, JellyPowder, Water }

[CreateAssetMenu(menuName = "SO/Ingradient")]
public class IngredientSO : ScriptableObject
{
    public IngredientType Type;
    public Sprite Icon;
    public Sprite IconHide;
    public Sprite IconOpen;
    public Sprite Material;
    public float Volume;
    public float VolumeOut;
    public float FromAngle;
    public float ToAngle;
}
