using System;

public interface IMakeItemStep
{
    void EnterStep(Action onDone);

    void ExitStep();
}
