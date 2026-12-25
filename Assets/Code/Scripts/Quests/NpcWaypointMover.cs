using System;
using System.Collections.Generic;
using UnityEngine;

public class NpcWaypointMover : MonoBehaviour, INpcMover
{
    [SerializeField] private float moveSpeed = 2.6f;
    [SerializeField] private float turnSpeed = 9f;
    [SerializeField] private float arrivalThreshold = 0.08f;

    private readonly List<Transform> _path = new();
    private int _waypointIndex;
    private Action _onArrived;
    private bool _isMoving;

    public bool IsMoving => _isMoving;

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        Stop();
        transform.SetPositionAndRotation(position, rotation);
    }

    public void MoveAlongPath(IReadOnlyList<Transform> waypoints, Action onArrived = null)
    {
        _path.Clear();
        _waypointIndex = 0;
        _onArrived = onArrived;

        if (waypoints != null)
        {
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] != null)
                {
                    _path.Add(waypoints[i]);
                }
            }
        }

        if (_path.Count == 0)
        {
            _isMoving = false;
            var callback = _onArrived;
            _onArrived = null;
            callback?.Invoke();
            return;
        }

        _isMoving = true;
    }

    public void Stop()
    {
        _isMoving = false;
        _path.Clear();
        _waypointIndex = 0;
        _onArrived = null;
    }

    private void Update()
    {
        if (!_isMoving)
            return;

        if (_waypointIndex >= _path.Count)
        {
            FinishPath();
            return;
        }

        Transform target = _path[_waypointIndex];
        if (target == null)
        {
            _waypointIndex++;
            return;
        }

        Vector3 currentPos = transform.position;
        Vector3 targetPos = target.position;
        Vector3 toTarget = targetPos - currentPos;
        Vector3 flatToTarget = new Vector3(toTarget.x, 0f, toTarget.z);

        if (flatToTarget.sqrMagnitude > 0.0004f)
        {
            Quaternion targetRot = Quaternion.LookRotation(flatToTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * turnSpeed);
        }

        float step = moveSpeed * Time.deltaTime;
        Vector3 nextPos = Vector3.MoveTowards(currentPos, targetPos, step);
        transform.position = nextPos;

        float remainingHorizontal = new Vector2(targetPos.x - nextPos.x, targetPos.z - nextPos.z).magnitude;
        if (remainingHorizontal <= arrivalThreshold && Mathf.Abs(targetPos.y - nextPos.y) <= arrivalThreshold + 0.15f)
        {
            transform.position = targetPos;
            _waypointIndex++;

            if (_waypointIndex >= _path.Count)
            {
                transform.rotation = target.rotation;
                FinishPath();
            }
        }
    }

    private void FinishPath()
    {
        _isMoving = false;
        var callback = _onArrived;
        _onArrived = null;
        _path.Clear();
        callback?.Invoke();
    }
}
