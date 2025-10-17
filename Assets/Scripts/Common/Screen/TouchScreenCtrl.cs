using System;
using System.Collections;
using UnityEngine;

public class TouchScreenCtrl : MonoBehaviour
{
    [SerializeField] protected AudioClip _audio;
    [SerializeField] protected ParticleSystem _effectPrefab;
    private bool isMobilePlatform = false;

    public bool SkipThisTime = false;

    void Start()
    {
#if UNITY_ANDROID || UNITY_IOS
        isMobilePlatform = true;
#endif

        if (isMobilePlatform)
        {
            Input.simulateMouseWithTouches = false;
            Input.multiTouchEnabled = false;
        }
    }

    void Update()
    {
        if (isMobilePlatform && Input.touchCount > 0)
        {
            StartCoroutine(WaitEndFrame(() =>
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == UnityEngine.TouchPhase.Began)
                {
                    Vector3 touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
                    touchPosition.z = 0;
                    ShowEffect(touchPosition, touch.position);
                }
            }));
        }
        else if (Input.GetMouseButtonDown(0))
        {
            StartCoroutine(WaitEndFrame(() =>
            {
                Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePosition.z = 0;
                ShowEffect(mousePosition, Input.mousePosition);
            }));
        }
    }

    protected virtual void ShowEffect(Vector3 position, Vector3 touchPosition)
    {
        if (_effectPrefab != null)
        {
            var ef = Instantiate(_effectPrefab);
            ef.transform.position = position;
        }
        if (_audio != null) AudioManager.Instance.PlaySoundEffect(_audio);
    }

    protected IEnumerator WaitEndFrame(Action callback)
    {
        yield return new WaitForEndOfFrame();
        if (SkipThisTime)
        {
            SkipThisTime = false;
        }
        else
        {
            callback?.Invoke();
        }
    }
}
