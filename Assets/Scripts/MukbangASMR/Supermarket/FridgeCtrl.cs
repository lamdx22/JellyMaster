using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FridgeCtrl : MonoBehaviour
{
    [SerializeField] Image _lightLeft, _lightRight;
    [Header("Door")]
    [SerializeField] Button _interactBtn;
    [SerializeField] Image _leftDoor, _rightDoor;
    [SerializeField] float _moveDistance;
    [SerializeField] float _timeDoor = 0.75f;
    [Header("Shinny")]
    [SerializeField] float _delayShinny = 5f;
    [SerializeField] float _timeMove = 1.2f;
    [SerializeField] float _fromX = 500, _toX = -500;
    [SerializeField] LeanTweenType _moveEase = LeanTweenType.easeOutCubic;

    Vector2 _originLeft, _originRight;

    Coroutine _coroutine;
    private void Awake()
    {
        _originLeft = _lightLeft.transform.localPosition;
        _originRight = _lightRight.transform.localPosition;
        _interactBtn.onClick.AddListener(Open);
    }

    private void OnEnable()
    {
        _coroutine = StartCoroutine(Shinny());
        _interactBtn.GetComponent<Image>().raycastTarget = true;
        _interactBtn.interactable = true;
        _leftDoor.transform.localPosition = Vector3.zero;
        _rightDoor.transform.localPosition = Vector3.zero;
        _leftDoor.GetComponent<TransformTweenAnim>().enabled = true;
        _rightDoor.GetComponent<TransformTweenAnim>().enabled = true;
    }

    private void OnDisable()
    {
        if (gameObject != null && _coroutine != null)
            StopCoroutine(_coroutine);
    }

    public void Open()
    {
        _interactBtn.GetComponent<Image>().raycastTarget = false;
        _interactBtn.interactable = false;
        _leftDoor.GetComponent<TransformTweenAnim>().enabled = false;
        _rightDoor.GetComponent<TransformTweenAnim>().enabled = false;
        _leftDoor.transform.LeanMoveLocalX(-_moveDistance, _timeDoor);
        _rightDoor.transform.LeanMoveLocalX(_moveDistance, _timeDoor);

    }

    public void Close()
    {
        _leftDoor.transform.LeanMoveLocalX(0, _timeDoor);
        _rightDoor.transform.LeanMoveLocalX(0, _timeDoor);
    }

    public IEnumerator Shinny()
    {
        LeanTween.value(gameObject, _fromX, _toX, _timeMove)
            .setOnUpdate((float val) =>
                {
                    _lightLeft.transform.LeanSetLocalPosX(_originLeft.x + val);
                    _lightRight.transform.LeanSetLocalPosX(_originRight.x - val);
                })
            .setEase(_moveEase);

        yield return new WaitForSeconds(_delayShinny);
        _coroutine = StartCoroutine(Shinny());
    }
}
