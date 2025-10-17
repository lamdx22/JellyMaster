using UnityEngine;
using UnityEngine.UI;

public class SoundClick : MonoBehaviour
{
    Button _button;
    private void Awake()
    {
        _button = GetComponent<Button>();
        this.enabled = false;
        _button?.onClick.AddListener(delegate
        {
            AudioManager.Instance.PlayAudioClick();
        });
    }
}
