using System;
using UnityEngine;
using UnityEngine.UI;

public class CompletedPanel : MonoBehaviour, IPanel
{
    [SerializeField] Button _makeBtn;
    [SerializeField] float _delay;
    [SerializeField] DecorCtrl _jellyCtrl;
    [SerializeField] AudioClip _completeSound;
    [SerializeField] Transform _itemAttachment;
    [SerializeField] AlphaTweenAnim _anim;

    private void Awake()
    {
    }

    public void ShowIntro(Action callbackOnComplete)
    {
        gameObject.SetActive(true);
        LeanTween.delayedCall(gameObject, _anim.Duration, () =>
        {
            callbackOnComplete?.Invoke();
        });
    }

    public void ShowOuttro(Action callbackOnComplete)
    {
        LeanTween.delayedCall(gameObject, _anim.Duration, () =>
        {
            callbackOnComplete?.Invoke();
            gameObject.SetActive(false);
        });
    }

    public void ShowCompletedPanel(GameObject item)
    {
        gameObject.SetActive(true);
        while (_itemAttachment.childCount > 0)
            DestroyImmediate(_itemAttachment.GetChild(0).gameObject);

        item.transform.SetParent(_itemAttachment);
        item.transform.LeanMoveLocal(Vector3.zero, 0.5f);
        AudioManager.Instance.PlaySoundEffect(_completeSound);
        LeanTween.delayedCall(_delay, () =>
        {
            UIManager.Instance.ShowGamePlayLivePanel();
        });
    }
}
