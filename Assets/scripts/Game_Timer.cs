using System;
using UnityEngine;

public class Game_Timer : MonoBehaviour
{
    [SerializeField] float duration = 30f;
    [SerializeField] bool autostart = false;
    [SerializeField] bool oneShot = true;

    public float TimeLeft { get; private set; }
    public float Duration => duration;
    public float Progress => duration > 0 ? TimeLeft / duration : 0f; // 1 → 0
    public bool IsRunning { get; private set; }

    public event Action Timeout;   // like the timeout signal

    void Start() { if (autostart) StartTimer(); }

    public void StartTimer(float newDuration = -1f){
        if (newDuration > 0) duration = newDuration;
        TimeLeft = duration;
        IsRunning = true;
    }

    public void Pause()  => IsRunning = false;
    public void Resume() => IsRunning = TimeLeft > 0;
    public void Stop()   { IsRunning = false; TimeLeft = 0; }

    private void FixedUpdate(){
        if (!IsRunning) return;

        TimeLeft -= Time.deltaTime;
        print(TimeLeft);
        if (TimeLeft > 0) return;

        TimeLeft = 0;
        IsRunning = false;
        Timeout?.Invoke();
        if (!oneShot) StartTimer(); // restart if repeating (unless a handler already did)
    }
}