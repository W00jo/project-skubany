using UnityEngine;

public struct InteractionContext
{
    public Camera Camera;
    public Transform Player;

    public RaycastHit Hit;

    public Vector2 MouseDelta;
    public Vector2 MousePos;
    public Vector3 GrabPointWorld;

    public float DeltaTime;
}
