using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CooldownCondition : TT.BaseCondition
{
    float _cooldownTime;
    public CooldownCondition(float cooldown)
    {
        this._cooldownTime = cooldown;
        this.SetSuitableCondition(true);
    }

    public override void ResetCondition()
    {
        this.SetSuitableCondition(false);
        LeanTween.delayedCall(_cooldownTime, () => { this.SetSuitableCondition(true); });
    }
}
