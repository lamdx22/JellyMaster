using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DetectDeviceIpad : MonoBehaviour
{
    public bool isTablet;
    CanvasScaler scaler;

    private void Awake()
    {
        isTablet = IsTablet();
        scaler = GetComponent<CanvasScaler>();
        scaler.matchWidthOrHeight = isTablet ? 1 : 0;
        StartCoroutine(DelayFrame());
    }

    IEnumerator DelayFrame()
    {
        yield return new WaitForEndOfFrame();
        //UIManager.Instance.CaculateSizeCanVas();
    }

    public bool IsTablet()
    {
        return Camera.main.aspect > 0.59f;
    }
}
