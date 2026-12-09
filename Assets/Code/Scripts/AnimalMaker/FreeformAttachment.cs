using UnityEngine;

public class FreeformAttachment
{
    private readonly Camera _mainCamera;

    public FreeformAttachment()
    {
        _mainCamera = Camera.main;
    }

    public T TryPlaceObject<T>(T objectToPlace, LayerMask layerMask) 
        where T : MonoBehaviour
    {
        Ray ray = _mainCamera.ScreenPointToRay(
            Input.mousePosition
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, layerMask))
            return null;

        var newObject = Object.Instantiate(objectToPlace);

        var rotation = Quaternion.FromToRotation(
            Vector3.up,
            hit.normal
        );

        newObject.transform.SetPositionAndRotation(hit.point, rotation);
        newObject.transform.SetParent(hit.transform, true);

        return newObject;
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