using UnityEngine;

public class AnimalController : MonoBehaviour
{
    [SerializeField] private ObjectRotationController objectRotationController;
    [SerializeField] private float rotationSpeed;

    public void Rotate(Vector2 delta)
    {
        objectRotationController.Rotate(delta, rotationSpeed);
    }
}
