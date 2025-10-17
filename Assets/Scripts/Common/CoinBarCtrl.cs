using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinBarCtrl : MonoBehaviour
{
    public const float DefaultTime = 0.7f;
    [SerializeField] Image _coinIcon;
    [SerializeField] TextMeshProUGUI _coinTxt;
    [SerializeField] bool _loadCoinFromData = true;

    int _curCoin;

    public Image CoinIcon => _coinIcon;

    public int CurrentCoin => _curCoin;

    private void OnEnable()
    {
        if (_loadCoinFromData)
        {
            _curCoin = UserData.Instance.Info.Coin;
            _coinTxt.text = TT.Utils.MoneyToString(_curCoin);
        }
    }

    public void SetCoinTxt(int coin)
    {
        _curCoin = coin;
        _coinTxt.text = TT.Utils.MoneyToString(coin);
    }

    public void AddCoin(int coin, float timeIncr = 0f)
    {
        int fromCoin = _curCoin;
        _curCoin += coin;
        LeanTween.value(fromCoin, fromCoin + coin, timeIncr).setOnUpdate((float val) =>
        {
            SetCoinTxt((int)val);
        });
    }

    void TakeCoin(int coin, float timeIncr = 0f)
    {
        int fromCoin = _curCoin;
        _curCoin = Mathf.Max(_curCoin - coin, 0);
        LeanTween.value(fromCoin, Mathf.Max(_curCoin - coin, 0), timeIncr).setOnUpdate((float val) =>
        {
            SetCoinTxt((int)val);
        });
    }
}
