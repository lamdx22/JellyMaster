using Spine;
using System.Collections.Generic;
using UnityEngine;
public class AfterEatState : BaseState
{
    bool _isPlay = false;
    DecorItemEmotionSO _toppingEmotion;
    protected override void Awake()
    {
        base.Awake();
        _toppingEmotion = Resources.Load<DecorItemEmotionSO>("SO/DecorItemEmotion/Topping1");
        _stateName = StateMachine.AfterEatState;
        _nextStates = new string[] { StateMachine.IdleState, StateMachine.BeforeEatState };
    }

    public override void EnterState()
    {
        _isPlay = true;
        var anims = _character.Skeleton.SkeletonData.Animations.ToArray();
        var item = _stateMachine.MukbangItem;

        if ((item as JellyMukbang) != null)
        {
            var jellyItem = item as JellyMukbang;
            var topping = jellyItem.DecorItems.Find(it => it.ItemType == DecorType.Topping1);
            if (topping != null)
            {
                string emotionAnim = GetAnimEmotion(anims, _toppingEmotion.Data[topping]);
                _isPlay = false;
                if (emotionAnim != null)
                {
                    _isPlay = true;
                    var emotionSound = GameManager.Instance.CharSound.GetEmotionSound(_toppingEmotion.Data[topping]);
                    AudioManager.Instance.PlaySoundEffect(emotionSound);
                    _character.PlayAnimByName(emotionAnim, false, (TrackEntry track) =>
                    {
                        _isPlay = false;
                    });
                }
            }
        }
        else
        {
            string emotionAnim = GetAnimEmotion(anims, item.GetEmotion());
            _isPlay = false;
            if (emotionAnim != null)
            {
                _isPlay = true;
                var emotionSound = GameManager.Instance.CharSound.GetEmotionSound(item.GetEmotion());
                AudioManager.Instance.PlaySoundEffect(emotionSound);
                _character.PlayAnimByName(emotionAnim, false, (TrackEntry track) =>
                {
                    _isPlay = false;
                });
            }
        }

        _stateMachine.MukbangItem = null;
    }

    public override string Execute(float dt)
    {
        if (_stateMachine.GetState(StateMachine.BeforeEatState).IsSuitable())
            return StateMachine.BeforeEatState;
        if (_isPlay) return StateName;

        for (int i = 0; i < _nextStates.Length; ++i)
        {
            var nextState = _stateMachine.GetState(_nextStates[i]);
            if (nextState == null) continue;
            if (nextState.IsSuitable()) return _nextStates[i];
        }
        return StateMachine.IdleState;
    }

    public override void ExitState()
    {

    }

    string GetAnimEmotion(Spine.Animation[] animations, EmotionType emotionType)
    {
        List<string> validableAnims = new List<string>();

        for (int i = 0; i < animations.Length; ++i)
        {
            if (animations[i].Name.Contains(emotionType.ToString().ToLower()))
                validableAnims.Add(animations[i].Name);
        }
        if (validableAnims.Count == 0) return null;
        return validableAnims[UnityEngine.Random.Range(0, validableAnims.Count)];
    }

    public override bool IsSuitable()
    {
        if (!_stateMachine.IsSelectItem)
        {
            return true;
        }

        return false;
    }
}
