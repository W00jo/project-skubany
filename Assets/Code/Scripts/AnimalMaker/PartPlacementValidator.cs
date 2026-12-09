using System;
using System.Linq;
using UnityEngine;

public class PartPlacementValidator
{
    public static bool CanPlace(AnimalPart part)
    {
        Physics.SyncTransforms();
        
        var nearbyColliders = new Collider[10];
        
        foreach (var newCollider in part.Colliders)
        {
            var n = Physics.OverlapBoxNonAlloc(
                newCollider.bounds.center,
                newCollider.bounds.extents,
                nearbyColliders,
                Quaternion.identity,
                ~0,
                QueryTriggerInteraction.Collide);

            for (var i = 0; i < n; i++)
            {
                var existingCollider = nearbyColliders[i];

                if (existingCollider.transform ==
                    part.transform.parent)
                    continue;

                if (existingCollider.transform == newCollider.transform)
                    continue;

                bool overlapping = Physics.ComputePenetration(
                    newCollider,
                    newCollider.transform.position,
                    newCollider.transform.rotation,
                    existingCollider,
                    existingCollider.transform.position,
                    existingCollider.transform.rotation,
                    out Vector3 direction,
                    out float distance
                );

                if (overlapping)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
