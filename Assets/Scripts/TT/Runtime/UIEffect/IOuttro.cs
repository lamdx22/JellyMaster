using System;

public interface IOuttro
{
    void ShowOuttro(Action callbackOnComplete);
    float OuttroDuration { get; }
}
