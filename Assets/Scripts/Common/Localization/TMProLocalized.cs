using Assets.SimpleLocalization.Scripts;
using TMPro;
using UnityEngine;

public class TMProLocalized : MonoBehaviour
{
    public string LocalizationKey;
    private TextMeshProUGUI textMeshPro;

    void Start()
    {
        textMeshPro = GetComponent<TextMeshProUGUI>();
        LocalizationManager.OnLocalizationChanged += Localize;
        Localize();
    }

    void OnDestroy()
    {
        LocalizationManager.OnLocalizationChanged -= Localize;
    }

    void Localize()
    {
        if (LocalizationKey != null && LocalizationKey != "")
            textMeshPro.text = LocalizationManager.Localize(LocalizationKey);
    }
}
