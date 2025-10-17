using AYellowpaper.SerializedCollections;
using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class IngredPot
{
    public float StartPos;
    public Image Icon;
}

public class PotCtrl : MonoBehaviour
{
    [SerializedDictionary]
    [SerializeField] SerializedDictionary<IngredientType, IngredPot> _ingredients;

    IngredientType _current;

    private void OnEnable()
    {
        foreach (var item in _ingredients)
        {
            item.Value.Icon.gameObject.SetActive(false);
        }

        _current = IngredientType.Water;
    }

    public void SetIngredSprite(IngredientType type, Sprite sprite)
    {
        _ingredients[type].Icon.sprite = sprite;
    }

    public void SetIngredientVolume(IngredientType type, float volume)
    {
        if (_current != type)
        {
            _current = type;
            _ingredients[type].Icon.gameObject.SetActive(true);
            _ingredients[type].Icon.rectTransform.anchoredPosition = new Vector2(0, _ingredients[type].StartPos);
        }
        else
        {
            _ingredients[type].Icon.rectTransform.anchoredPosition = new Vector2(0, _ingredients[type].StartPos * volume);
        }
    }
}
