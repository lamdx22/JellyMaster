using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class FitToScreen : MonoBehaviour
{
    Canvas _canvas;
    RectTransform _rectTransform;

    private IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();
        Fit();
    }

    public void Fit()
    {
        _canvas = GetComponentInParent<Canvas>();
        _rectTransform = this.GetComponent<RectTransform>();

        Vector2 targetSize = _rectTransform.sizeDelta;
        Vector2 screenSize = _canvas.GetComponent<RectTransform>().sizeDelta;


        float scaleX = screenSize.x / targetSize.x;
        float scaleY = screenSize.y / targetSize.y;

        _rectTransform.localScale = Vector3.one * Mathf.Max(scaleX, scaleY);
    }

    public void Fit(Canvas canvas)
    {
        _canvas = canvas;
        _rectTransform = this.GetComponent<RectTransform>();

        Vector2 targetSize = _rectTransform.sizeDelta;
        Vector2 screenSize = _canvas.GetComponent<RectTransform>().sizeDelta;


        float scaleX = screenSize.x / targetSize.x;
        float scaleY = screenSize.y / targetSize.y;

        _rectTransform.localScale = Vector3.one * Mathf.Max(scaleX, scaleY);
    }
}
