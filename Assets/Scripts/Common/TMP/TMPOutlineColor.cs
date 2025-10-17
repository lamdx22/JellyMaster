using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TMPOutlineColor : MonoBehaviour
{
    [SerializeField] float _width;
    [SerializeField] Color32 _color;
    [SerializeField] TextMeshProUGUI _text;

    public Color32 C => _color;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        StartCoroutine(WaitEndFrame());
    }

    IEnumerator WaitEndFrame()
    {
        yield return new WaitForEndOfFrame();

        _text.outlineWidth = _width;
        _text.outlineColor = _color;
    }
}
