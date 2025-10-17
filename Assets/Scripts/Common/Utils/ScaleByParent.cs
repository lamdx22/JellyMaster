using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ScaleByParent : MonoBehaviour
{
    [SerializeField] protected float _defaultOffset;
    [SerializeField] protected bool _byParentW;

    protected RectTransform _rectTransform;
    protected RectTransform _parentRect;

    public virtual void Fit(float offset)
    {
        if (_rectTransform == null) _rectTransform = GetComponent<RectTransform>();
        if (_parentRect == null) _parentRect = transform.parent.GetComponent<RectTransform>();

        Vector2 size = _rectTransform.sizeDelta;
        Vector2 parentSize = _parentRect.sizeDelta;

        float scale = 1f;

        scale = (_byParentW) ? (parentSize.x / Mathf.Max(size.x, size.y)) : (parentSize.y / Mathf.Max(size.x, size.y));
        scale = (scale * _defaultOffset) * offset;

        _rectTransform.localScale = Vector3.one * scale;
    }
}
