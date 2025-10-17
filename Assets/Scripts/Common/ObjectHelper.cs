using System;
using System.Collections;
using UnityEngine;

public class ObjectHelper : SingletonDontDestroy<ObjectHelper>
{
    public event Action<float> onUpdate;
    protected virtual void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    public Coroutine WaitForEndFrame(Action callback)
    {
        return StartCoroutine(Wait(callback));
    }

    public Coroutine DelayCallback(float delay, Action callback)
    {
        return StartCoroutine(Wait(delay, callback));
    }

    IEnumerator Wait(Action callback)
    {
        yield return new WaitForEndOfFrame();
        callback?.Invoke();
    }

    IEnumerator Wait(float delay, Action callback)
    {
        yield return new WaitForSeconds(delay);
        callback?.Invoke();
    }

    private void Update()
    {
        onUpdate?.Invoke(Time.deltaTime);
    }
}
