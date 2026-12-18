using UnityEditor.PackageManager;
using UnityEngine;

public class FreeformAttachment
{
    private ComponentRaycaster _raycaster;

    public FreeformAttachment(ComponentRaycaster raycaster)
    {
        _raycaster = raycaster;
    }

    public bool TryPlaceObject<T>(T objectToPlace, LayerMask layerMask, float angleOffset, out T newObject, out T parent) 
        where T : MonoBehaviour
    {
        parent = _raycaster.GetObject<T>(layerMask, out var hit);

        if (!parent)
        {
            newObject = null;

            return false;
        }

        newObject = Object.Instantiate(objectToPlace);
        parent = hit.transform.gameObject.GetComponentInParent<T>();

        ObjectPlacer.FromRaycast(newObject.transform, hit, rotationOffset: angleOffset);

        newObject.transform.SetParent(parent ? parent.transform : hit.transform, true);

        return true;
    }

    public bool CheckPlacement(LayerMask layerMask, float angleOffset, out Vector3 position, out Quaternion rotation)
    {
        var gameObject = _raycaster.GetGameObject(layerMask, out var hit);

        if (!gameObject)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;

            return false;
        }

        position = hit.point;
        
        var surfaceRotation = Quaternion.FromToRotation(
            Vector3.up,
            hit.normal
        );

        rotation = Quaternion.AngleAxis(angleOffset, hit.normal)
                   * surfaceRotation;

        return true;
    }
}