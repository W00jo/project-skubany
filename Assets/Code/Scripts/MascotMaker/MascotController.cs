using UnityEngine;

public class MascotController : MonoBehaviour
{
    [SerializeField] private ObjectRotationController objectRotationController;
    [SerializeField] private float rotationSpeed;

    public void Rotate(Vector2 delta)
    {
        objectRotationController.Rotate(delta, rotationSpeed);
    }
}
