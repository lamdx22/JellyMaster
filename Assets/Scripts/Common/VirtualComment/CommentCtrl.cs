using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Comment
{
    public Sprite Avt;
    public Sprite FrameCmt;
    public string Content;
    public bool IsUser = false;
}

public class CommentCtrl : MonoBehaviour
{
    [Header("References")]
    [SerializeField] protected TextMeshProUGUI _commentTxt;
    [SerializeField] protected Image _avatar;
    [SerializeField] protected Image _avtFrame;
    [SerializeField] protected Image _cmtFrame;
    [SerializeField] protected SkeletonGraphic _skeleton;
    [Header("Informations")]
    [SerializeField] protected string _nameColor;
    [SerializeField] protected int _nameSize;

    public bool Init(Comment comment)
    {
        _avatar.gameObject.SetActive(!comment.IsUser);
        _skeleton.gameObject.SetActive(comment.IsUser);
        _avatar.sprite = comment.Avt;
        if (comment.FrameCmt != null)
            _cmtFrame.sprite = comment.FrameCmt;
        _commentTxt.text = comment.Content;
        int ranIndex = UnityEngine.Random.Range(0, 20);
        string emojiFormat = $"<sprite name=emoji_{ranIndex}>";

        string formatContent = comment.Content.Replace("(emoji)", emojiFormat);
        _commentTxt.text = formatContent;
        return true;
    }
}
