using Assets.SimpleLocalization.Scripts;
using AYellowpaper.SerializedCollections;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VirtualCommentCtrl : MonoBehaviour
{
    [Header("References")]
    [SerializeField] protected CommentCtrl _commentPrefab;

    [Header("Informations")]
    [SerializeField] float _delayComment;
    [SerializeField] AudioClip _sound;
    [SerializeField] SerializedDictionary<string, TextArraySO> _commentDatas;
    [SerializeField] TextArraySO _botNameData;
    [SerializeField] Sprite[] _botAvatarts;

    [Header("Effect Informations")]
    [SerializeField] float _delayEffect;
    [SerializeField] float _spacing;
    [SerializeField] int _maxShow;
    [SerializeField] LeanTweenType _easeMove;

    LinkedList<CommentCtrl> _commentShowing = new LinkedList<CommentCtrl>();

    bool _showNext = false;

    Coroutine _coroutine;

    Queue<Comment> _commentQueue = new Queue<Comment>();

    private void OnDisable()
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    public virtual bool Init(TextArraySO bots, TextArraySO comments)
    {
        if (bots == null || comments == null || bots.Texts.Length == 0 || comments.Texts.Length == 0)
        {
            Debug.LogWarning("Bots or Comments is null!");
            return false;
        }
        this._botNameData = bots;
        return true;
    }

    public virtual void Clear()
    {
        _commentQueue.Clear();
    }

    public virtual void StartComment()
    {
        _showNext = true;
        _commentShowing.Clear();
        _coroutine = StartCoroutine(StartShowComment());
    }

    public virtual void Stop()
    {
        _showNext = false;
    }

    public virtual void AddCmt(Comment comment)
    {
        _commentQueue.Enqueue(comment);
    }

    IEnumerator StartShowComment()
    {
        while (_showNext)
        {
            Vector2 sizeDelta = _commentPrefab.GetComponent<RectTransform>().sizeDelta;
            float moveY = sizeDelta.y + _spacing;
            // move up comments
            foreach (var cmt in _commentShowing)
            {
                if (cmt == null) continue;
                LeanTween.moveLocalY(cmt.gameObject, cmt.transform.localPosition.y + moveY, _delayEffect).setEase(_easeMove);
            }

            // move new comment
            var comment = Instantiate(_commentPrefab, transform);
            comment.Init(GetCommet());
            _commentShowing.AddFirst(comment);

            if (_sound != null) AudioManager.Instance.PlaySoundEffect(_sound);

            // hide last comment
            if (_commentShowing.Count > _maxShow)
            {
                LeanTween.alphaCanvas(_commentShowing.Last.Value.GetComponent<CanvasGroup>(), 0, _delayEffect).setEase(_easeMove).destroyOnComplete = true;
                _commentShowing.RemoveLast();
            }
            yield return new WaitForSeconds(_delayComment);
        }
    }

    Comment GetCommet()
    {
        if (_commentQueue.Count <= 0)
        {
            _commentQueue.Enqueue(new Comment()
            {
                Avt = RandBotAvatar(),
                Content = RandComment()
            });
        }

        return _commentQueue.Dequeue();
    }

    protected virtual Tuple<string, string> RandomBotAndComment()
    {
        var cmt = _commentDatas[LocalizationManager.Language];
        int randBot = UnityEngine.Random.Range(0, _botNameData.Texts.Length);
        int randCmt = UnityEngine.Random.Range(0, cmt.Texts.Length);
        return new Tuple<string, string>(_botNameData.Texts[randBot], cmt.Texts[randCmt]);
    }

    protected virtual string RandBotName()
    {
        int randBotName = UnityEngine.Random.Range(0, _botNameData.Texts.Length);
        return _botNameData.Texts[randBotName];
    }

    protected virtual string RandComment()
    {
        var cmt = _commentDatas[LocalizationManager.Language];
        int randCmt = UnityEngine.Random.Range(0, cmt.Texts.Length);
        return cmt.Texts[randCmt];
    }

    protected virtual Sprite RandBotAvatar()
    {
        int randAvt = UnityEngine.Random.Range(0, _botAvatarts.Length);
        return _botAvatarts[randAvt];
    }
}
