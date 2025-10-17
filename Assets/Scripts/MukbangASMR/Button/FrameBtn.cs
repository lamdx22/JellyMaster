using UnityEngine;
using UnityEngine.UI;

public class FrameBtn : MonoBehaviour
{
    [SerializeField] Image _frame;

    bool _lastVal = true;
    Button _btn;

    private void Awake()
    {
        if (!_frame.enabled) this.enabled = false;
        _btn = GetComponent<Button>();
    }

    private void Update()
    {
        if (_btn.interactable != _lastVal)
        {
            _frame.enabled = _btn.interactable;
            _lastVal = _btn.interactable;
        }
    }
}
