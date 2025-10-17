using System.Collections.Generic;
using UnityEngine;

public class StepBarCtrl : MonoBehaviour
{
    [SerializeField] List<StepIconCtrl> _stepIcons;

    public void SetStateStep(int step, StepState state)
    {
        _stepIcons[step].State = state;
    }

    public void ResetBar()
    {
        _stepIcons.ForEach(step => step.State = StepState.Wait);
    }
}
