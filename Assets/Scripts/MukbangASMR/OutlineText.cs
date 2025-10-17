using TMPro;
using UnityEngine;

public class OutlineText : MonoBehaviour
{
    [SerializeField] TextMaterialSO _textMaterialSO;
    [SerializeField] TMP_Text _tmpText;

    public TextMaterialSO SO => _textMaterialSO;

    void Start()
    {
        _tmpText = GetComponent<TMP_Text>();
        if (_tmpText == null || _textMaterialSO == null) return;

        // Make sure to create a new instance of the material to avoid affecting other texts
        _tmpText.fontMaterial = new Material(_tmpText.fontMaterial);

        // Set the outline thickness for this specific text
        _tmpText.fontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, _textMaterialSO.OutlineThickness);

        // Set the outline color for this specific text
        _tmpText.fontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, _textMaterialSO.OutlineColor);

        // Set the Face Dilate for this specific text
        _tmpText.fontMaterial.SetFloat(ShaderUtilities.ID_FaceDilate, _textMaterialSO.FaceDilate);
        _tmpText.UpdateMeshPadding();
    }
}
