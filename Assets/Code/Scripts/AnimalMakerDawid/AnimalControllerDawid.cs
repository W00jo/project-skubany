using UnityEngine;

public class AnimalControllerDawid : MonoBehaviour
{
    [SerializeField] private ObjectRotationControllerDawid objectRotationController;
    [SerializeField] private float rotationSpeed;

    public void Rotate(Vector2 delta)
    {
        if (objectRotationController != null)
            objectRotationController.Rotate(delta, rotationSpeed);
    }
}
