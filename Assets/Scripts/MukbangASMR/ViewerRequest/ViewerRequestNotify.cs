using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ViewerRequest
{
    public List<DecorItemSO> Items;
    public int Reward;
    public Sprite BotAvt;
    public string BotName;

    public override bool Equals(object obj)
    {
        ViewerRequest other = obj as ViewerRequest;
        if (other == null) return false;
        for (int i = 0; i < Items.Count; ++i)
        {
            if (Items[i].ItemType == DecorType.Plate) continue;
            if (!other.Items.Any(item => item.name.Equals(Items[i].name))) return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}

public class ViewerRequestNotify : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _rewardTxt;
    [SerializeField] DecorCtrl _icon;
    [SerializeField] Image _botAvt;
    [SerializeField] TextMeshProUGUI _botName;

    public void SetRequest(ViewerRequest reward)
    {
        _icon.SetDecorItems(reward.Items);
        _rewardTxt.text = reward.Reward.ToString();
        _botAvt.sprite = reward.BotAvt;
        _botName.text = reward.BotName;
    }
}
