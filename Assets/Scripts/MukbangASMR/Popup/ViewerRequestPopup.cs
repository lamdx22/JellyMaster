using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ViewerRequestPopup : Popup
{
    [SerializeField] TextMeshProUGUI _rewardTxt;
    [SerializeField] DecorCtrl _icon;
    [SerializeField] Image _botAvt;
    [SerializeField] TextMeshProUGUI _botName;

    public void ShowPanel(ViewerRequest request)
    {
        if (request != null)
        {
            _icon.SetDecorItems(request.Items);
            _rewardTxt.text = request.Reward.ToString();
            _botAvt.sprite = request.BotAvt;
            _botName.text = request.BotName;
        }
        this.ShowPopup();
    }
}
