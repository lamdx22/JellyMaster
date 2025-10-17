using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class PlayAnimPet : MonoBehaviour
{
    [SerializeField] SkeletonGraphic _skeleton;

    Button _button;
    bool _canPlayAnim = true;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() =>
        {
            if (_canPlayAnim)
            {
                _canPlayAnim = false;

            }
        });
    }
}
