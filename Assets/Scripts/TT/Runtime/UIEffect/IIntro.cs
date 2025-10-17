using System;

public interface IIntro
{
    void ShowIntro(Action callbackOnComplete);
    float IntroDuration { get; }
}
