using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClaimCoinCtrl : MonoBehaviour
{
    [SerializeField] AudioClip _claimSound;
    [Header("Coin")]
    [SerializeField] Image _overlay;
    [SerializeField] RectTransform _holder;
    [SerializeField] protected float _delaySpawn = 0.1f, _waitMove = 0.5f;
    [Header("Coin Txt")]
    [SerializeField] TextMeshProUGUI _coinTxt;
    [SerializeField] float _timeMove, _moveY;
    [SerializeField] LeanTweenType _easeMove;

    List<CoinAnim> _coins = new List<CoinAnim>();
    Coroutine _spawnCoroutine, _moveCoroutine;

    int _countDone;
    Action _callOnDone;
    Action _onFirstFinish;

    protected virtual void Awake()
    {
        _coins = GetComponentsInChildren<CoinAnim>(true).ToList();
    }

    protected virtual void OnDisable()
    {
        if (gameObject != null)
        {
            if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
            if (_spawnCoroutine != null) StopCoroutine(_spawnCoroutine);
            _coins.ForEach(coin =>
            {
                if (coin != null)
                {
                    coin.gameObject.SetActive(false);
                }
            });
        }
    }

    public virtual void PlayAnim(
        Vector3 fromPos,
        Vector3 toTarget,
        int coin, bool showCoin, bool disableTouch = true,
        Action onFirstFinish = null, Action callOnDone = null)
    {
        _overlay.raycastTarget = disableTouch;
        gameObject.SetActive(true);
        _countDone = 0;
        _callOnDone = callOnDone;
        _onFirstFinish = onFirstFinish;

        _coinTxt.gameObject.SetActive(showCoin);
        if (showCoin)
        {
            _coinTxt.transform.position = fromPos;
            _coinTxt.text = "+" + coin.ToString();
            var seq = LeanTween.sequence();
            seq.append(_coinTxt.transform.LeanMoveY(fromPos.y + _moveY, _timeMove).setEase(_easeMove));
            seq.append(() =>
            {
                _coinTxt.gameObject.SetActive(false);
            });
        }

        _holder.position = fromPos;
        Vector2 pos = toTarget;
        _spawnCoroutine = StartCoroutine(SpawnCoin());
        _moveCoroutine = StartCoroutine(MoveCoin(pos));
    }

    protected virtual IEnumerator SpawnCoin()
    {
        for (int i = 0; i < _coins.Count; i++)
        {
            _coins[i].Spawn();
            yield return new WaitForSeconds(_delaySpawn);
        }
    }

    protected virtual IEnumerator MoveCoin(Vector2 toPos)
    {
        for (int i = 0; i < _coins.Count; i++)
        {
            yield return new WaitForSeconds(_delaySpawn);
            _coins[i].MoveToTarget(toPos, OnCoinMoveDone);
        }
    }

    protected virtual void OnCoinMoveDone()
    {
        _countDone++;
        if (_countDone == 1) _onFirstFinish?.Invoke();
        AudioManager.Instance.PlaySoundEffect(_claimSound);
        if (_countDone >= _coins.Count)
        {
            _callOnDone?.Invoke();
            _callOnDone = null;
            gameObject.SetActive(false);
        }
    }
}
