using UnityEngine;
using UnityEngine.UI;

public class Screenshot : MonoBehaviour
{
    [SerializeField] RawImage _screenshootIMG;
    [SerializeField] Vector2 _offsetPosition;

    public void SetInfo(Texture2D image, Vector2 position)
    {
        _screenshootIMG.texture = image;
        //_screenshootIMG.SetNativeSize();
        _screenshootIMG.GetComponent<RectTransform>().sizeDelta = new Vector2(image.width, image.height);
        //_screenshootIMG.transform.position = position + _offsetPosition;
    }
}
