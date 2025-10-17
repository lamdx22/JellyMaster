//using Coffee.UIExtensions;
using UnityEngine;
using UnityEngine.UI;

public class FanCtrl : MonoBehaviour
{

    [SerializeField] Image _fanWing;
    [SerializeField] float _fanSpeed;
    [SerializeField] float _accelerationTime = 0.5f;
    //[SerializeField] UIParticle _freezeEffect;
    [SerializeField] AudioClip _playSound;
    [SerializeField] GameObject _tutorialObject;

    float _curSpeed;
    Vector3 _offset;

    bool _calTimeMove;

    public bool BlockControl = true;

    public float TimeFanMoved { get; private set; }
    private void Awake()
    {
        _curSpeed = 0;
    }

    private void OnEnable()
    {
        TimeFanMoved = 0;
        _calTimeMove = false;
        //_freezeEffect.StopEmission();
    }

    private void OnDisable()
    {
        _curSpeed = 0;
        AudioManager.Instance?.StopSoundLoop();
    }

    //private void Update()
    //{
    //    if (Input.touchCount > 0)
    //    {
    //        if (BlockControl) return;

    //        if (Input.GetTouch(0).phase == TouchPhase.Began)
    //        {
    //            _tutorialObject.SetActive(false);
    //            /*if (AudioManager.Instance.CheckOnVibration())
    //                Handheld.Vibrate();*/
    //            AudioManager.Instance.PlaySoundLoop(_playSound);
    //            _freezeEffect.StartEmission();
    //            float curSpeed = _curSpeed;
    //            _calTimeMove = true;
    //            LeanTween.value(curSpeed, _fanSpeed, _accelerationTime).setOnUpdate((float val) =>
    //            {
    //                _curSpeed = val;
    //            });
    //            _offset = transform.position - GetTouchPosition();
    //            transform.position = GetPosition();
    //        }
    //        else if (Input.GetTouch(0).phase == TouchPhase.Moved)
    //        {
    //            transform.position = GetPosition();
    //        }
    //        else if (Input.GetTouch(0).phase == TouchPhase.Ended)
    //        {
    //            _freezeEffect.StopEmission();
    //            _tutorialObject.SetActive(true);
    //            AudioManager.Instance.StopSoundLoop();
    //            float curSpeed = _curSpeed;
    //            _calTimeMove = false;
    //            LeanTween.value(curSpeed, 0, _accelerationTime).setOnUpdate((float val) =>
    //            {
    //                _curSpeed = val;
    //            });
    //        }
    //    }

    //    Vector3 newAngle = _fanWing.transform.eulerAngles;
    //    newAngle.z = newAngle.z + _curSpeed * Time.deltaTime;
    //    _fanWing.transform.eulerAngles = newAngle;
    //    if (_calTimeMove) TimeFanMoved += Time.deltaTime;
    //}

    private enum InputPhase { None, Began, Moved, Ended }

    private void Update()
    {
        // unified input handling: supports real touch (mobile) and mouse (Editor)
        InputPhase phase = InputPhase.None;

        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began) phase = InputPhase.Began;
            else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) phase = InputPhase.Moved;
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) phase = InputPhase.Ended;
        }
        else
        {
            if (Input.GetMouseButtonDown(0)) phase = InputPhase.Began;
            else if (Input.GetMouseButton(0)) phase = InputPhase.Moved;
            else if (Input.GetMouseButtonUp(0)) phase = InputPhase.Ended;
        }

        if (phase != InputPhase.None)
        {
            if (BlockControl) return;

            if (phase == InputPhase.Began)
            {
                if (_tutorialObject) _tutorialObject.SetActive(false);
                /*if (AudioManager.Instance.CheckOnVibration())
                    Handheld.Vibrate();*/
                AudioManager.Instance.PlaySoundLoop(_playSound);
                //_freezeEffect.StartEmission();
                float curSpeed = _curSpeed;
                _calTimeMove = true;
                LeanTween.value(curSpeed, _fanSpeed, _accelerationTime).setOnUpdate((float val) =>
                {
                    _curSpeed = val;
                });
                _offset = transform.position - GetTouchPosition();
                transform.position = GetPosition();
            }
            else if (phase == InputPhase.Moved)
            {
                transform.position = GetPosition();
            }
            else if (phase == InputPhase.Ended)
            {
                //_freezeEffect.StopEmission();
                if (_tutorialObject) _tutorialObject.SetActive(true);
                AudioManager.Instance.StopSoundLoop();
                float curSpeed = _curSpeed;
                _calTimeMove = false;
                LeanTween.value(curSpeed, 0, _accelerationTime).setOnUpdate((float val) =>
                {
                    _curSpeed = val;
                });
            }
        }

        Vector3 newAngle = _fanWing.transform.eulerAngles;
        newAngle.z = newAngle.z + _curSpeed * Time.deltaTime;
        _fanWing.transform.eulerAngles = newAngle;
        if (_calTimeMove) TimeFanMoved += Time.deltaTime;
    }

    Vector3 GetPosition()
    {
        Vector3 position = GetTouchPosition() + _offset;

        return VectorUtils.ClampVector3(position, Vector3.zero, Screen.safeArea.size);
    }

    Vector3 GetTouchPosition()
    {
#if UNITY_EDITOR
        return Input.mousePosition;
#else
        return Input.GetTouch(0).position;
#endif
    }
}
