using System.Collections.Generic;
using TT;
using UnityEngine;
using UnityEngine.UI;

public class LuckyDessertCtrl : MonoBehaviour
{
    [SerializeField] Animator _control;
    [SerializeField] Button _playBtn;
    [SerializeField] Transform _attachmentPoint;
    [SerializeField] SlotShelfCtrl _item;
    [SerializeField] List<SlotShelfCtrl> _items;
    [SerializeField] float _from, _to, _time;
    [SerializeField] BasketCtrl _basketCtrl;

    private void Awake()
    {
        _playBtn.onClick.AddListener(Pick);
    }

    private void OnEnable()
    {
        _item.gameObject.SetActive(false);
        _playBtn.interactable = true;
    }

    void Pick()
    {
        if (_basketCtrl.IsFull)
        {
            UIManager.Instance.Notify.Show("Cart full");
            return;
        }

        _control.enabled = false;
        //_control.Play("control-pick");
        AudioManager.Instance.PlaySoundEffect(GameManager.Instance.GameSound.GetSound("drag"));
        var rectTrans = _control.transform.Find("control").GetComponent<RectTransform>();
        float w = rectTrans.rect.width;
        var seq = LeanTween.sequence();
        _playBtn.interactable = false;
        seq.append(LeanTween.value(_from, _to, _time).setOnUpdate((float val) =>
        {
            rectTrans.sizeDelta = new Vector2(w, val);
        }));
        seq.append(() =>
        {
            var targetItem = RandomUtils.Random(_items.ToArray());
            _item.gameObject.SetActive(true);
            _item.Init(targetItem.Item);
            _item.transform.localPosition = Vector3.zero;
        });
        seq.append(LeanTween.value(_to, _from, _time).setOnUpdate((float val) =>
        {
            rectTrans.sizeDelta = new Vector2(w, val);
        }));
        seq.append(() =>
        {
            _control.enabled = true;
            Observer.Instance.NotifyWithData(ObserverTopic.OnPickItem, _item);
            _item.gameObject.SetActive(false);
        });
        seq.append(LeanTween.delayedCall(2f, () => _playBtn.interactable = true));
    }
}
