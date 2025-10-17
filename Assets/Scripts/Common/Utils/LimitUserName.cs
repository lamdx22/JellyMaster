using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text.RegularExpressions;

public class LimitUserName : MonoBehaviour
{
    [SerializeField] int _minCharacters;
    TMP_InputField _inputField;

    string _currentName;

    void Start()
    {
        _inputField = GetComponent<TMP_InputField>();
        _inputField.onValueChanged.AddListener(OnValueChanged);
        _inputField.onSubmit.AddListener(OnSubmit);
        _inputField.onSelect.AddListener(OnSelect);
    }

    void OnSelect(string val)
    {
        _currentName = val;
    }

    void OnValueChanged(string newVal)
    {
        string formattedName = Regex.Replace(newVal, @"\b\w", m => m.Value.ToUpper());
        _inputField.text = formattedName;
    }

    void OnSubmit(string val)
    {
        if (val.Length < _minCharacters)
        {
            Debug.Log("Min");
            _inputField.text = _currentName;
        }
    }
}
