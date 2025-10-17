using UnityEngine;

public class GameTimer : SingletonDontDestroy<GameTimer>
{
    public float ElapsedTime;
    public void StartTimer()
    {
        enabled = true;
        ElapsedTime = 0;
    }

    public void StopTimer()
    {
        enabled = false;
    }

    private void Update()
    {
        ElapsedTime += Time.deltaTime;
    }
}
