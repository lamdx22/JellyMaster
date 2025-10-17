using UnityEngine;
using UnityEngine.UI;

public class ClickButton : MonoBehaviour
{
    [SerializeField] bool _loadDefaultScale = true;
    float _defaultScale = 1f;
    private Button _button;
    SpringUtils.tDampedSpringMotionParams springPram = new SpringUtils.tDampedSpringMotionParams();

    private float frequency = 15f;
    private float dampingRatio = 0.5f;
    private float offsetSpringFeel = 0.15f;
    private float currentScale;
    float velScale;

    void Start()
    {
        if (_button == null) Init();
    }

    public bool Init()
    {
        _button = GetComponent<Button>();
        if (_loadDefaultScale) _defaultScale = _button.transform.localScale.x;
        this.enabled = false;
        _button?.onClick.AddListener(delegate
        {
            this.enabled = true;
            currentScale = offsetSpringFeel;
        });
        return true;
    }

    private void Update()
    {
        SpringUtils.CalcDampedSpringMotionParams(ref springPram, Time.deltaTime, frequency, dampingRatio);
        SpringUtils.UpdateDampedSpringMotion(ref currentScale, ref velScale, 0, in springPram);
        Vector3 newLocalScale = new Vector3(_defaultScale - currentScale, _defaultScale + currentScale, transform.localScale.z);
        transform.localScale = newLocalScale;
    }
}
