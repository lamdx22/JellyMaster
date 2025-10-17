using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GelatoStep : MonoBehaviour
{
    [SerializeField] List<Image> _iceScreams;
    [SerializeField] List<Image> _toppings;

    [ContextMenu("LoadComponents")]
    void LoadComponents()
    {
        _iceScreams = new List<Image>();
        _toppings = new List<Image>();
        for (int i = 0; i < 3; ++i)
        {
            _iceScreams.Add(transform.Find("Ice-" + (i + 1).ToString()).GetComponent<Image>());
        }
        for (int i = 0; i < 5; ++i)
        {
            _toppings.Add(transform.Find("Topping-" + (i + 1).ToString()).GetComponent<Image>());
        }
    }

    public void SetDecorItems(List<DecorItemSO> decorItems)
    {
        int countDecorItem = 0;
        for (int i = 0; i < decorItems.Count; ++i)
        {
            switch (decorItems[i].ItemType)
            {
                case DecorType.Cup:
                    break;
                case DecorType.Icecream:
                    countDecorItem++;
                    break;
                case DecorType.GelatoTopping:
                    break;
            }
        }
    }
}
