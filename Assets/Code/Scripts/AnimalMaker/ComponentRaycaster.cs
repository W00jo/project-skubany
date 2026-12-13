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


    public bool CheckHit(LayerMask layerMask, out RaycastHit hitInfo)
    {
        Ray ray = _mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        return Physics.Raycast(ray, out hitInfo, layerMask);
    }

    public bool CheckHit(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
    {
        var direction = (point - _mainCamera.transform.position).normalized;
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
        var hit = CheckHit(point, layerMask, out hitInfo);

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
    public T GetObject<T>(Vector3 point, LayerMask layerMask, out RaycastHit hitInfo)
        where T : MonoBehaviour
    {
        var gameObject = GetGameObject(point, layerMask, out hitInfo);

        if (gameObject)
            return gameObject.GetComponentInParent<T>();

        return null;
    }
}
