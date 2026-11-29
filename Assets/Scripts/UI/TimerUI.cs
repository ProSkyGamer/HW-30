#region

using UnityEngine;
using UnityEngine.UI;

#endregion

public abstract class TimerUI : MonoBehaviour
{
    [SerializeField] private Button _startTimer;
    [SerializeField] private Button _toggleTimer;
    [SerializeField] private Button _stopTimer;

    protected Timer.Timer Timer;

    public void Initialize(Timer.Timer timer)
    {
        Timer = timer;

        InitializeUI();

        Timer.TimeLeft.Changed += OnTimerUpdated;
    }

    private void InitializeUI()
    {
        _startTimer.onClick.AddListener(StartTimerButtonClicked);
        _toggleTimer.onClick.AddListener(ToggleTimerButtonClicked);
        _stopTimer.onClick.AddListener(StopTimerButtonClicked);

        UpdateTimerButtonAvailability();
        InitializeUIInternal();
    }

    protected abstract void InitializeUIInternal();

    protected abstract void OnTimerUpdated(float value);

    private void StartTimerButtonClicked()
    {
        if (Timer.State.Value != TimerState.Stopped)
            return;

        Timer.Start();

        UpdateTimerButtonAvailability();
    }

    private void ToggleTimerButtonClicked()
    {
        if (Timer.State.Value == TimerState.Stopped)
            return;

        if (Timer.State.Value == TimerState.Running)
            Timer.Pause();
        else
            Timer.Resume();
    }

    private void StopTimerButtonClicked()
    {
        if (Timer.State.Value == TimerState.Stopped)
            return;

        Timer.Stop();

        UpdateTimerButtonAvailability();
    }

    private void UpdateTimerButtonAvailability()
    {
        TimerState timerState = Timer.State.Value;

        _startTimer.interactable = timerState == TimerState.Stopped;
        _toggleTimer.interactable = timerState != TimerState.Stopped;
        _stopTimer.interactable = timerState != TimerState.Stopped;
    }

    private void OnDestroy()
    {
        Timer.TimeLeft.Changed -= OnTimerUpdated;
    }
}