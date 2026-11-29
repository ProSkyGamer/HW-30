#region

using System.Collections.Generic;
using UnityEngine;

#endregion

public class HeartsTimerUI : TimerUI
{
    [SerializeField] private Transform _heartPrefab;
    [SerializeField] private Transform _heartsContainer;
    private readonly List<Transform> _hearts = new();

    protected override void InitializeUIInternal()
    {
        SetTime(Timer.TimeLeft.Value);
    }

    protected override void OnTimerUpdated(float value)
    {
        SetTime(value);
    }

    private void SetTime(float currentTime)
    {
        foreach (Transform toDelete in _hearts)
        {
            if (toDelete != _heartsContainer)
                Destroy(toDelete.gameObject);
        }

        _hearts.Clear();

        for (int i = 0; i < currentTime; i++)
        {
            Transform newHeart = Instantiate(_heartPrefab, _heartsContainer);
            _hearts.Add(newHeart);
        }
    }
}