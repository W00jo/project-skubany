using System;
using System.Collections;
using UnityEngine;

public class ObjectRotationControllerDawid : MonoBehaviour
{
    [SerializeField] private Transform objTransform;
    [SerializeField] private float maxRotationSpeed;
    [SerializeField] private float rotationDrag = 2;

    private Transform _cameraTransform;
    private Vector3 _currentRotation;

    public Vector3 RotationEuler => objTransform.localEulerAngles;

    private Coroutine _snapAndRotateRoutine;

    public Action OnSnapAndRotate;
    public Action OnSnapAndTilt;

    private Transform ActiveCameraTransform => _cameraTransform != null ? _cameraTransform : (Camera.main != null ? Camera.main.transform : null);

    private void Start()
    {
        if (Camera.main != null)
            _cameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        if (Camera.main != null)
            _cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (_currentRotation.magnitude > 0)
        {
            objTransform.RotateAround(objTransform.position, _currentRotation, _currentRotation.magnitude);
            _currentRotation = Vector3.MoveTowards(_currentRotation, Vector3.zero, rotationDrag);
        }
    }

    public void Rotate(Vector2 delta, float speed)
    {
        _currentRotation = Vector3.ClampMagnitude(GetRotateVector(speed * delta), maxRotationSpeed);
    }

    public void SnapAndRotate(Vector3 rotation, Vector2Int direction, float time)
    {
        if (_snapAndRotateRoutine != null)
            StopCoroutine(_snapAndRotateRoutine);

        _snapAndRotateRoutine = StartCoroutine(SnapAndRotateRoutine(rotation, direction, time));
        OnSnapAndRotate?.Invoke();
    }

    public void SnapAndTilt(Vector3 rotation, int direction, float time)
    {
        if (_snapAndRotateRoutine != null)
            StopCoroutine(_snapAndRotateRoutine);

        _snapAndRotateRoutine = StartCoroutine(SnapAndTiltRoutine(rotation, -direction, time));
        OnSnapAndTilt?.Invoke();
    }

    public void Tilt(float value)
    {
        var cam = ActiveCameraTransform;
        if (cam == null) return;
        objTransform.Rotate(cam.forward, -value, Space.World);
    }

    public void SetRotation(Vector3 rotationEuler)
    {
        objTransform.localEulerAngles = GetSetVector(rotationEuler);
    }

    public void SetRotation(Quaternion rotation)
    {
        objTransform.localRotation = rotation;
    }

    private Vector3 GetSetVector(Vector3 inVector)
    {
        return inVector;
    }

    private Vector3 GetRotateVector(Vector2 inVector)
    {
        var cam = ActiveCameraTransform;
        if (cam == null) return Vector3.zero;
        return -inVector.x * cam.up + inVector.y * cam.right;
    }

    private IEnumerator SnapAndRotateRoutine(Vector3 rotation, Vector2Int direction, float time)
    {
        var snapped = Quaternion.Euler(rotation.GetSnappedRotation(90));
        var offset = Quaternion.AngleAxis(90, new Vector3(-direction.y, direction.x));
        var targetRotation = offset * snapped;

        yield return HandleRotation(targetRotation, time);
    }

    private IEnumerator SnapAndTiltRoutine(Vector3 rotation, int direction, float time)
    {
        var snapped = Quaternion.Euler(rotation.GetSnappedRotation(90));
        var offset = Quaternion.AngleAxis(direction * 90, Vector3.forward);
        var targetRotation = offset * snapped;

        yield return HandleRotation(targetRotation, time);
    }

    private IEnumerator HandleRotation(Quaternion endRotation, float time)
    {
        var cam = ActiveCameraTransform;
        var startQuaternion = objTransform.localRotation;
        var endQuaternion = cam != null ? endRotation.GetOriginalRotation(cam) : endRotation;
        var elapsed = 0f;

        while (elapsed < time)
        {
            SetRotation(Quaternion.Slerp(startQuaternion, endQuaternion, elapsed / time));
            elapsed += Time.deltaTime;
            yield return null;
        }

        SetRotation(Quaternion.Slerp(startQuaternion, endQuaternion, 1));
    }
}
