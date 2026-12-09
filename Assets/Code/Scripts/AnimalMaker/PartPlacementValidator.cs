using System;
using System.Linq;
using UnityEngine;

public class PartPlacementValidator
{
    private Collider[] _colliders;
    private LayerMask _layerMask;

    public PartPlacementValidator(int bufferSize, LayerMask layerMask)
    {
        _colliders = new Collider[bufferSize];
        _layerMask = layerMask;
    }
    
    public bool CanPlace(AnimalPart part)
    {
        Physics.SyncTransforms();
        
        foreach (var newCollider in part.Colliders)
        {
            var count = Physics.OverlapBoxNonAlloc(
                newCollider.bounds.center,
                newCollider.bounds.extents,
                _colliders,
                Quaternion.identity,
                _layerMask,
                QueryTriggerInteraction.Collide);

            if (count == _colliders.Length)
            {
                Debug.LogWarning("Overlap buffer may be full.");
            }

            for (var i = 0; i < count; i++)
            {
                var existingCollider = _colliders[i];

                if (existingCollider.transform.parent ==
                    part.transform.parent)
                    continue;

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
