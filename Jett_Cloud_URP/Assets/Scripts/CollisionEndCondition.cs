using System;
using UnityEngine;

public class CollisionEndCondition : MonoBehaviour, IEndCondition
{
    public event Action Ended;

    private void OnCollisionEnter(Collision other)
    {
        Ended?.Invoke();
    }
}
