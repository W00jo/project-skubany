using TMPro;
using UnityEngine;

public class ComponentRaycaster
{
    private readonly Camera _mainCamera;

    public ComponentRaycaster()
    {
        _mainCamera = Camera.main;
        Physics.queriesHitTriggers = false;
    }

    private Vector3 WorldMousePosition() => _mainCamera.ScreenToWorldPoint(Input.mousePosition);


    public bool CheckHit(LayerMask layerMask, out RaycastHit hitInfo)
    {
        Ray ray = _mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        return CheckHit(ray, layerMask, out hitInfo);
    }
    public bool CheckHit(Ray ray,LayerMask layerMask, out RaycastHit hitInfo)
    {
        return Physics.Raycast(ray, out hitInfo, layerMask);
    }

    public bool CheckHitFromCamera(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
    {
        Ray ray = _mainCamera.ScreenPointToRay(point);

        return Physics.Raycast(ray, out hitInfo, layerMask);
    }

    public bool CheckHitFromPlane(Plane dragPlane, LayerMask layerMask, out RaycastHit hitInfo)
    {
        Ray mouseRay = _mainCamera.ScreenPointToRay(Input.mousePosition);

        if (dragPlane.Raycast(mouseRay, out float distance))
        {
            Vector3 planePoint = mouseRay.GetPoint(distance);

            Ray groundRay = new Ray(planePoint - dragPlane.normal * 100f, dragPlane.normal
            );

            if (Physics.Raycast(groundRay, out hitInfo, float.PositiveInfinity, layerMask))
            {
                return true;
            }
        }

        hitInfo = default;
        return false;
    }

    private bool CheckHit(Vector3 pointA, Vector3 pointB, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var direction = (pointB - pointA).normalized;
        var ray = new Ray(Camera.main.transform.position, direction);

        return Physics.Raycast(ray, out hitInfo, layerMask);
    }


    public GameObject GetGameObject(LayerMask layerMask, out RaycastHit hitInfo)
    {
        var hit = CheckHit(layerMask, out hitInfo);

        return hit ? hitInfo.transform.gameObject : null;
    }
    public GameObject GetGameObject(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var hit = CheckHitFromCamera(point, layerMask, out hitInfo);

        return hit ? hitInfo.transform.gameObject : null;
    }
    public GameObject GetGameObjectFromPlane(Plane plane, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var hit = CheckHitFromPlane(plane, layerMask, out hitInfo);

        return hit ? hitInfo.transform.gameObject : null;
    }
    public GameObject GetGameObject(Ray ray, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var hit = CheckHit(ray, layerMask, out hitInfo);

        return hit ? hitInfo.transform.gameObject : null;
    }

    public GameObject GetGameObjectFromMouse(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
        => GetGameObject(WorldMousePosition(), point, layerMask, out hitInfo);

    private GameObject GetGameObject(Vector3 pointA, Vector3 pointB, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var hit = CheckHit(pointA, pointB, layerMask, out hitInfo);

        return hit ? hitInfo.transform.gameObject : null;
    }


    public T GetObject<T>(LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObject(layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }
    public T GetObject<T>(Ray ray, LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObject(ray, layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }

    public T GetObject<T>(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObject(point, layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }
    public T GetObjectFromPlane<T>(Plane plane, LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObjectFromPlane(plane, layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }
    public T GetObjectFromMouse<T>(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObjectFromMouse(point, layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }

    public Plane CreatePlane(Vector3 point)
    {
        return new Plane(point + _mainCamera.transform.forward * 100, -_mainCamera.transform.forward);
    }
}
