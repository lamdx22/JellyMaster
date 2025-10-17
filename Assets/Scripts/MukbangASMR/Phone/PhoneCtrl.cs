using System;
using UnityEngine;
using UnityEngine.UI;

public class PhoneCtrl : MonoBehaviour
{
    [SerializeField] Image _phoneIcon, _notiIcon, _vibrantIcon;
    [SerializeField] float _timePerVibrant = 0.05f;
    [SerializeField] float _amplitude = 8;
    [SerializeField] float _delay;

    [ContextMenu("Test")]
    public void PlayNotice(Action callOnDone)
    {
        _phoneIcon.transform.eulerAngles = new Vector3(0, 0, _amplitude);
        _vibrantIcon.gameObject.SetActive(true);
        _notiIcon.gameObject.SetActive(false);

        var rectTransform = GetComponent<RectTransform>();
        /*if (AudioManager.Instance.CheckOnVibration())
            Handheld.Vibrate();*/
        _phoneIcon.transform.LeanRotate(new Vector3(0, 0, -_amplitude), _timePerVibrant)
            .setLoopPingPong(6)
            .setOnComplete(() =>
            {
                callOnDone?.Invoke();
                _phoneIcon.transform.eulerAngles = new Vector3(0, 0, 0);
                _vibrantIcon.gameObject.SetActive(false);
                _notiIcon.gameObject.SetActive(true);
            });
    }

    private void OnDisable()
    {
        if (gameObject != null)
            LeanTween.cancel(gameObject);
        if (_phoneIcon != null)
            LeanTween.cancel(_phoneIcon.gameObject);
    }

    public void HidePhone()
    {
        GetComponent<TransformTweenAnim>().Revert();
    }
}
