using System;
using UnityEngine;

public class TimeoutEndCondition : MonoBehaviour, IEndCondition
{
    [SerializeField] private float duration = 1f;
    private float _timer;
    private bool _ended;
    public event Action Ended;

    private void Update()
    {
        if (_ended) return;
        _timer += Time.deltaTime;
        if (_timer > duration)
        {
            _ended = true;
            Ended?.Invoke();
        }
    }
}
