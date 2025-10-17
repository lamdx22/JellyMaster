using Spine;
using System;
using UnityEngine;
public class CoolingStep : BaseMakeJellyStep
{
    [SerializeField] float _timeMakeCool = 1.5f;

    public override void EnterStep(Action onDone)
    {
        base.EnterStep(onDone);

        _panel.Fan.gameObject.SetActive(true);
        _panel.TimeProcess.gameObject.SetActive(true);
        _panel.Infinity.gameObject.SetActive(true);

        _panel.Fan.BlockControl = false;
        _panel.TimeProcess.MaxValue = _timeMakeCool;
        _panel.TimeProcess.MinValue = 0;
        _panel.TimeProcess.CurrentValue = 0;
        _panel.TimeProcess.onDone += OnCoolDone;
    }

    private void Update()
    {
        if (!_panel.Fan.BlockControl)
        {
            _panel.TimeProcess.CurrentValue = _panel.Fan.TimeFanMoved;
        }
    }

    void OnCoolDone()
    {
        _panel.TimeProcess.onDone -= OnCoolDone;
        _panel.MoldSelection.AnimationState.SetAnimation(0, "transform", false)
            .Complete += (TrackEntry track) =>
        {
            _panel.Fan.BlockControl = true;
            ExitStep();
        };
    }

    public override void ExitStep()
    {
        UIManager.Instance.FadeTransition.Transition(() =>
        {
            _panel.Fan.gameObject.SetActive(false);
            _panel.TimeProcess.gameObject.SetActive(false);
            _panel.Infinity.gameObject.SetActive(false);
            OnDoneStep();
        });
    }
}
