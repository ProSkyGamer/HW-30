#region

using System.Collections;
using Rects;
using UnityEngine;

#endregion

namespace Timer
{
    public class Timer
    {
        private readonly MonoBehaviour _coroutineRunner;

        public ReactVariable<float> TimeLeft { get; } = new();

        public ReactVariable<float> TotalTime { get; } = new();

        public ReactVariable<TimerState> TimerState = new ReactVariable<TimerState>(global::TimerState.Paused);

        private Coroutine _timerCoroutine;

        public Timer(float totalTime, MonoBehaviour coroutineRunner)
        {
            if (totalTime <= 0)
            {
                Debug.LogError("Timer cannot be less than 0!");

                return;
            }

            if (coroutineRunner == null)
            {
                Debug.LogError("Coroutine runner is null!");

                return;
            }

            TotalTime.Value = totalTime;
            TimeLeft.Value = TotalTime.Value;
            _coroutineRunner = coroutineRunner;
        }

        public void Start()
        {
            if (TimerState.Value is not global::TimerState.Stopped)
                return;

            TimeLeft.Value = TotalTime.Value;

            _timerCoroutine = _coroutineRunner.StartCoroutine(ProcessTimer());

            TimerState.Value = global::TimerState.Running;
        }

        public void Pause()
        {
            if (TimerState.Value is not global::TimerState.Running)
                return;

            if (_timerCoroutine != null)
                _coroutineRunner.StopCoroutine(_timerCoroutine);

            _timerCoroutine = null;

            TimerState.Value = global::TimerState.Paused;
        }

        public void Resume()
        {
            if (TimerState.Value is not global::TimerState.Paused)
                return;

            if (_timerCoroutine == null)
                _timerCoroutine = _coroutineRunner.StartCoroutine(ProcessTimer());

            TimerState.Value = global::TimerState.Running;
        }

        public void Stop()
        {
            if (TimerState.Value is not global::TimerState.Running)
                return;

            if (_timerCoroutine != null)
                _coroutineRunner.StopCoroutine(_timerCoroutine);

            _timerCoroutine = null;

            TimerState.Value = global::TimerState.Stopped;
        }

        private IEnumerator ProcessTimer()
        {
            while (TimeLeft.Value > 0)
            {
                TimeLeft.Value -= Time.deltaTime;

                if (TimeLeft.Value < 0f)
                    TimeLeft.Value = 0f;

                yield return null;
            }
        }
    }
}