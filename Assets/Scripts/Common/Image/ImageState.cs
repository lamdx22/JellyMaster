using UnityEngine;
using UnityEngine.UI;

public enum IMGState { ON, OFF }

[RequireComponent(typeof(Image))]
public class ImageState : MonoBehaviour
{
    [SerializeField] Image _image;
    [SerializeField] Sprite _on, _off;

    public void SetState(IMGState state)
    {
        if (_image == null) _image = GetComponent<Image>();

        switch (state)
        {
            case IMGState.ON:
                _image.sprite = _on;
                break;
            case IMGState.OFF:
                _image.sprite = _off;
                break;
        }

    }
}
