using TMPro;
using UnityEngine;

public class DailyRewardSlot : MonoBehaviour
{
    [SerializeField] GameObject _icon;
    [SerializeField] GameObject _seal;
    [SerializeField] TextMeshProUGUI _coinTxt, _dayTxt;

    public bool Init(int coin, int day)
    {
        _coinTxt.text = coin.ToString();
        _dayTxt.text = "Day " + day.ToString();
        _icon.gameObject.SetActive(true);
        _seal.gameObject.SetActive(false);
        return true;
    }

    public void SetClaimed()
    {
        _coinTxt.gameObject.SetActive(false);
        _icon.gameObject.SetActive(false);
        _seal.gameObject.SetActive(true);
    }
}
