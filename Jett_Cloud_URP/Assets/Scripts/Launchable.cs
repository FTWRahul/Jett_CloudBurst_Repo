using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Launchable : MonoBehaviour, ILaunchable
{
    private Rigidbody _rigidbody;
    public event Action Ended;

    protected virtual void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        foreach (var condition in GetComponents<IEndCondition>())
        {
            condition.Ended += OnEnd;
        }
    }

    public void Launch(Vector3 direction, float force)
    {
        _rigidbody.velocity = direction * force;
    }

    public void SetGravity(bool enabled)
    {
        _rigidbody.useGravity = enabled;
    }

    private void OnEnd()
    {
        Ended?.Invoke();
    }
}
