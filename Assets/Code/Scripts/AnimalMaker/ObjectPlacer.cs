using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class ObjectPlacer
{
    public static void FromRaycastWithParent(Transform objectToPlace, RaycastHit hitInfo, float additionalSpace = 0)
    {
        FromRaycast(objectToPlace, hitInfo, additionalSpace);

        objectToPlace.transform.SetParent(hitInfo.transform.parent, true);
    }

    public static void FromRaycast(Transform objectToPlace, RaycastHit hitInfo, float additionalSpace = 0)
    {
        var position = hitInfo.point + additionalSpace * hitInfo.normal;
        var rotation = Quaternion.FromToRotation(
            Vector3.up,
            hitInfo.normal
        );

        objectToPlace.transform.SetPositionAndRotation(position, rotation);
    }
}