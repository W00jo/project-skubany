using System;
using System.Collections.Generic;
using UnityEngine;

public interface INpcMover
{
    bool IsMoving { get; }
    void TeleportTo(Vector3 position, Quaternion rotation);
    void MoveAlongPath(IReadOnlyList<Transform> waypoints, Action onArrived = null);
    void Stop();
}
