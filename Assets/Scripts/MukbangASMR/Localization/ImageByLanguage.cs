using Assets.SimpleLocalization.Scripts;
using AYellowpaper.SerializedCollections;
using System;
using UnityEngine;
using UnityEngine.UI;

public class ImageByLanguage : MonoBehaviour
{
    [SerializeField] Image _image;
    [SerializeField][SerializedDictionary] SerializedDictionary<GameLanguage, Sprite> _languages;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        LocalizationManager.OnLocalizationChanged += Localize;
        Localize();
    }

    private void OnDestroy()
    {
        LocalizationManager.OnLocalizationChanged -= Localize;
    }

    void Localize()
    {
        _image.sprite = _languages[(GameLanguage)Enum.Parse(typeof(GameLanguage), LocalizationManager.Language)];
        _image.SetNativeSize();
    }
}
