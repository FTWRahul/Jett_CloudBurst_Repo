using System;
using UnityEngine;

public interface ILaunchable
{
    event Action Ended;
    void Launch(Vector3 direction, float force);
    void SetGravity(bool enabled);
}
