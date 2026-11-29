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

        private readonly ReactVariable<float> _timeLeft = new();

        private readonly ReactVariable<float> _totalTime = new();

        private readonly ReactVariable<TimerState> _state = new(TimerState.Stopped);

        public IReadonlyReactVariable<float> TotalTime => _totalTime;

        public IReadonlyReactVariable<float> TimeLeft => _timeLeft;

        public IReadonlyReactVariable<TimerState> State => _state;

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

            _totalTime.Value = totalTime;
            _timeLeft.Value = TotalTime.Value;
            _coroutineRunner = coroutineRunner;
        }

        public void Start()
        {
            if (State.Value is not TimerState.Stopped)
                return;

            _timeLeft.Value = TotalTime.Value;

            _timerCoroutine = _coroutineRunner.StartCoroutine(ProcessTimer());

            _state.Value = TimerState.Running;
        }

        public void Pause()
        {
            if (State.Value is not TimerState.Running)
                return;

            if (_timerCoroutine != null)
                _coroutineRunner.StopCoroutine(_timerCoroutine);

            _timerCoroutine = null;

            _state.Value = TimerState.Paused;
        }

        public void Resume()
        {
            if (State.Value is not TimerState.Paused)
                return;

            if (_timerCoroutine == null)
                _timerCoroutine = _coroutineRunner.StartCoroutine(ProcessTimer());

            _state.Value = TimerState.Running;
        }

        public void Stop()
        {
            if (State.Value is not TimerState.Running)
                return;

            if (_timerCoroutine != null)
                _coroutineRunner.StopCoroutine(_timerCoroutine);

            _timerCoroutine = null;

            _state.Value = TimerState.Stopped;
        }

        private IEnumerator ProcessTimer()
        {
            while (TimeLeft.Value > 0)
            {
                _timeLeft.Value -= Time.deltaTime;

                if (TimeLeft.Value < 0f)
                    _timeLeft.Value = 0f;

                yield return null;
            }
        }
    }
}