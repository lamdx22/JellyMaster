using UnityEngine;

public class DoorCtrl : MonoBehaviour
{
    [SerializeField] RectTransform _leftDoor;
    [SerializeField] RectTransform _rightDoor;
    [SerializeField] float _time;
    [SerializeField] LeanTweenType _openEase, _closeEase;

    float _xLeftOrigin, _xRightOrigin;

    private void Awake()
    {
        _xLeftOrigin = _leftDoor.rect.width / 2f;
        _xRightOrigin = _rightDoor.rect.width / 2f;
    }

    public void OpenDoor(bool playAnim)
    {
        gameObject.SetActive(true);
        float yLeft = _leftDoor.anchoredPosition.y;
        float yRight = _rightDoor.anchoredPosition.y;

        LeanTween.cancel(gameObject);
        if (playAnim)
        {
            LeanTween.value(gameObject, _xLeftOrigin, -_xLeftOrigin, _time).setOnUpdate((float val) =>
            {
                _leftDoor.anchoredPosition = new Vector2(val, yLeft);
            }).setEase(_openEase);

            LeanTween.value(gameObject, -_xRightOrigin, _xRightOrigin, _time).setOnUpdate((float val) =>
            {
                _rightDoor.anchoredPosition = new Vector2(val, yRight);
            }).setEase(_openEase).setOnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
        else
        {
            _leftDoor.anchoredPosition = new Vector2(-_xLeftOrigin, yLeft);
            _rightDoor.anchoredPosition = new Vector2(_xRightOrigin, yRight);
        }
    }

    public void CloseDoor(bool playAnim)
    {
        gameObject.SetActive(true);
        float yLeft = _leftDoor.anchoredPosition.y;
        float yRight = _rightDoor.anchoredPosition.y;

        LeanTween.cancel(gameObject);
        if (playAnim)
        {
            LeanTween.value(gameObject, -_xLeftOrigin, _xLeftOrigin, _time).setOnUpdate((float val) =>
            {
                _leftDoor.anchoredPosition = new Vector2(val, yLeft);
            });

            LeanTween.value(gameObject, _xRightOrigin, -_xRightOrigin, _time).setOnUpdate((float val) =>
            {
                _rightDoor.anchoredPosition = new Vector2(val, yRight);
            }).setOnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }
        else
        {
            _leftDoor.anchoredPosition = new Vector2(_xLeftOrigin, yLeft);
            _rightDoor.anchoredPosition = new Vector2(-_xRightOrigin, yRight);
        }
    }
}
