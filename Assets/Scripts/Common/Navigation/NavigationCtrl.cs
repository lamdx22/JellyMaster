using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NavigationCtrl<Type> : MonoBehaviour where Type : Enum
{
    #region References
    [Header("References")]
    [SerializeField] protected Transform _holder;
    [SerializeField] protected Button _prefab;
    [SerializeField] protected GameObject _markObject;
    #endregion

    protected Dictionary<Type, Button> _elements = new Dictionary<Type, Button>();
    public Type SelectedType { protected set; get; }

    public Action<Type> OnChangeSelect;
    protected virtual bool Init()
    {
        foreach (Type type in System.Enum.GetValues(typeof(Type)))
        {
            var slot = Instantiate(_prefab, _holder);
            slot.gameObject.name = type.ToString();
            slot.onClick.AddListener(() => { ChangeSelected(type); });
            _elements.Add(type, slot);
        }

        return true;
    }

    protected virtual void ChangeSelected(Type type)
    {
        if (SelectedType.Equals(type)) return;
        OnChangeSelect?.Invoke(type);
        SelectedType = type;
        _markObject.transform.SetParent(_elements[SelectedType].transform);
        _markObject.transform.localPosition = Vector3.zero;
    }
}
