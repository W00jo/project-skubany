using UnityEngine;

public class FreeformAttachment
{
    private ComponentRaycaster _raycaster;

    public FreeformAttachment(ComponentRaycaster raycaster)
    {
        _raycaster = raycaster;
    }

    public bool TryPlaceObject<T>(T objectToPlace, LayerMask layerMask, out T newObject, out T parent) 
        where T : MonoBehaviour
    {
        parent = _raycaster.GetObject<T>(layerMask, out var hit);

        if (!parent)
        {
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
        var gameObject = _raycaster.GetGameObject(layerMask, out var hit);

        if (!gameObject)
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