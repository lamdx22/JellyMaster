using UnityEngine;

[RequireComponent(typeof(GrayscaleImage))]
public class UnlockByLevel : MonoBehaviour
{
    [SerializeField] int _levelRequire;

    GrayscaleImage _grayscaleIMG;

    private void Awake()
    {
        _grayscaleIMG = GetComponent<GrayscaleImage>();
    }

    private void OnEnable()
    {
        _grayscaleIMG.SetState(!Unlocked());
    }

    public bool Unlocked()
    {
        int exp = UserData.Instance.Info.Exp;
        int level = LevelUtils.GetLevel("User", exp);
        return level >= _levelRequire;
    }
}
