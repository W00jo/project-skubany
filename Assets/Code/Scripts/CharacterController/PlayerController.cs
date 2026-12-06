using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private MovementController movementController;
    // [SerializeField] private SurfaceController surfaceController;

    private void Start()
    {
        if (movementController != null)
            movementController.OnMoveChanged.AddListener(ToggleSurfaceCheck);
    }

    private void OnDestroy()
    {
        if (movementController != null)
            movementController.OnMoveChanged.RemoveListener(ToggleSurfaceCheck);
    }

    private void ToggleSurfaceCheck(bool active)
    {
        // TODO: Re-enable when SurfaceController is added
        // if (active)
        // {
        //     surfaceController.BeginCheck();
        // }
        // else
        // {
        //     surfaceController.EndCheck();
        // }
    }
}
