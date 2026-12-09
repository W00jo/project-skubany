using UnityEngine;

public class FreeformAttachment
{
    private readonly Camera _mainCamera;

    public FreeformAttachment()
    {
        _mainCamera = Camera.main;
    }

    public bool TryPlaceObject<T>(T objectToPlace, LayerMask layerMask, out T newObject, out T parent) 
        where T : MonoBehaviour
    {
        Ray ray = _mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, layerMask))
        {
            parent = null;
            newObject = null;

            return false;
        }

        newObject = Object.Instantiate(objectToPlace);

        var rotation = Quaternion.FromToRotation(
            Vector3.up,
            hit.normal
        );

        parent = hit.transform.gameObject.GetComponentInParent<T>();

        newObject.transform.SetPositionAndRotation(hit.point, rotation);
        newObject.transform.SetParent(parent ? parent.transform : hit.transform, true);

        return true;
    }

    public bool CheckPlacement(LayerMask layerMask, out Vector3 position, out Quaternion rotation)
    {
        Ray ray = _mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, layerMask))
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;

            return false;
        }

        position = hit.point;
        
        rotation = Quaternion.FromToRotation(
            Vector3.up,
            hit.normal
        );

        return true;
    }
}