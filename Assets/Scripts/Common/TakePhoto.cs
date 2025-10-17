using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public interface IPhoto
{
    public void TakeScreenshotNow(UnityAction _callBack, UnityAction _callBackDelay, object _dataCharacterShow);
    public void CleanPhoto();
}

public class TakePhoto : MonoBehaviour, IPhoto
{
    [SerializeField] RawImage _imageHolder;
    [SerializeField] ParticleSystem plash;
    [SerializeField] Button _screenshotBtn;
    [SerializeField] AudioClip _camShoot;
    [SerializeField] RectTransform _characterGround, _target;

    [SerializeField] float _offset;
    [SerializeField] List<GameObject> _disnableObjects, _enableObjects;

    Texture2D _photoScreenShot;


    private int INDEX_SAVE_IMAGE
    {
        get
        {
            return PlayerPrefs.GetInt("INDEX_SAVE_IMAGE", 0);
        }
        set
        {
            PlayerPrefs.SetInt("INDEX_SAVE_IMAGE", value);
            PlayerPrefs.Save();
        }
    }

    void Awake()
    {
        _screenshotBtn?.onClick.AddListener(delegate
        {
            //FirebaseAnalyticHandle.ins.LogEvent("play_camera", "count", _count);
            StartCoroutine(TakeScreenshotAndSave(_photoScreenShot));
            _screenshotBtn.gameObject.SetActive(false);
        });
    }

    private void OnDisable()
    {
        CleanPhoto();
    }

    private IEnumerator TakeScreenshotAndSave(Texture2D _texture)
    {
        TakeScreenshotNow(null, null, null);
        yield return new WaitForEndOfFrame();
    }

    IEnumerator RecordFrame(UnityAction onPhoto, UnityAction onPhotoDelay, object _dataCharacterShow)
    {
        _disnableObjects.ForEach(obj => obj.SetActive(false));
        yield return new WaitForEndOfFrame();
        _screenshotBtn.gameObject.SetActive(true);
        _photoScreenShot = ScreenCapture.CaptureScreenshotAsTexture();

        if (plash != null)
        {
            plash.gameObject.SetActive(true);
            plash.Play();
        }

        //AudioMixerManager.Instance.PlaySoundEffect(_camShoot);
        yield return new WaitForSeconds(0.5f);
        _imageHolder.texture = _photoScreenShot;
        _imageHolder.SetNativeSize();

        // fit img
        //FitToFrame();

        onPhoto?.Invoke();

        //Observer.Instance.Notify(MissionType.TakePhoto.ToString());

        StartCoroutine(WaitAndShow(onPhotoDelay));
    }

    /*void FitToFrame()
    {
        float maxH = _imageHolder.rectTransform.rect.height;
        float charGroundPos = RectTransformUtility.WorldToScreenPoint(Camera.main, _characterGround.position).y;
        float h = maxH - charGroundPos;

        var parentRect = _imageHolder.transform.parent.GetComponent<RectTransform>();
        float wParent = parentRect.rect.width;

        float scale = 1f;
        scale = _target.rect.height / h;

        if (_imageHolder.rectTransform.rect.width * scale < parentRect.rect.width)
        {
            scale = (wParent - _offset * 2f) / _imageHolder.rectTransform.rect.width;
        }

        _imageHolder.transform.localScale = Vector3.one * scale;
    }*/

    IEnumerator WaitAndShow(UnityAction onPhoto)
    {
        yield return new WaitForSeconds(0.5f);
        onPhoto?.Invoke();
        _disnableObjects.ForEach(obj => obj.SetActive(true));
        //_showPopup.ShowPopup();
    }

    public void CleanPhoto()
    {
        Object.Destroy(_photoScreenShot);
        if (plash != null)
        {
            plash.gameObject.SetActive(false);
        }
    }

    public void TakeScreenshotNow(UnityAction onPhoto, UnityAction onPhotoDelay, object _dataCharacterShow)
    {
        StartCoroutine(RecordFrame(onPhoto, onPhotoDelay, _dataCharacterShow));
    }

    public void SavePhotoToDevice()
    {
        if (_imageHolder.texture != null)
        {
            NativeGallery.Permission permission = NativeGallery.SaveImageToGallery(_imageHolder.texture as Texture2D, "LiveStar", "LiveStar_" + INDEX_SAVE_IMAGE + ".png", (success, path) => Debug.Log("Media save result: " + success + " " + path));
        }
    }
}
