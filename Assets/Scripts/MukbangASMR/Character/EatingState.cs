using Spine;
using System.Linq;

public class EatingState : BaseState
{
    bool _isPlay = false;

    SupermarketItemMukbang _item;
    protected override void Awake()
    {
        base.Awake();
        _stateName = StateMachine.EatingState;
        _nextStates = new string[] { StateMachine.BeforeEatState, StateMachine.AfterEatState };
    }

    public override void EnterState()
    {
        _isPlay = true;
        _stateMachine.MukbangItem.Consume();
        var anims = _character.Skeleton.SkeletonData.Animations.ToArray();

        if (_stateMachine.MukbangItem is SupermarketItemMukbang)
        {
            _item = _stateMachine.MukbangItem as SupermarketItemMukbang;
            if (_item.ToolCase == ToolCase.Drink) _item.Icon.enabled = false;
        }

        var supermarketItem = _stateMachine.MukbangItem as SupermarketItemMukbang;

        _character.PlayAnimByName(supermarketItem != null ? GetAnimName(anims, supermarketItem.Item) : StateMachine.EatingState
            , false, (TrackEntry track) =>
        {
            _isPlay = false;
        });
    }

    public override string Execute(float dt)
    {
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
        if (_stateMachine.MukbangItem is SupermarketItemMukbang)
        {
            if (_item.ToolCase == ToolCase.Drink) _item.Icon.enabled = true;
            _item = null;
        }
    }

    public override bool IsSuitable()
    {
        if (_stateMachine.IsSelectItem
            && _stateMachine.Distance() <= _stateMachine.DistanceEating)
        {
            return true;
        }

        return false;
    }

    string GetAnimName(Spine.Animation[] anims, MukbangItemSO item)
    {
        string result = StateMachine.EatingState;
        var anim = anims.ToList().Find(it => it.Name.Equals(item.name));
        if (anim != null) result = anim.Name;
        return result;
    }
}
