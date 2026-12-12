using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class MoveObjectState : IState, IMakerState
{
    private const float DRAG_HEIGHT_ADDITION = 0.06f;
    
    private ComponentRaycaster _raycaster;
    private PartPlacementValidator _validator;
    private PartsHierarchy _hierarchy;
    private LayerMask _partsLayer;

    private bool _dragging;
    private Vector3 _lastValidHitPoint;
    private IEnumerable<AnimalPart> _children;
    private AnimalPart _draggingPart;
    private AnimalPart _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;

    public MoveObjectState(ComponentRaycaster raycaster, PartPlacementValidator validator, PartsHierarchy hierarchy, LayerMask partsLayer)
    {
        _raycaster = raycaster;
        _validator = validator;
        _hierarchy = hierarchy;

        _partsLayer = partsLayer;
    }
    
    public void Update()
    {
        if (!_dragging || !_raycaster.CheckHit(_partsLayer, out var hitInfo))
        {
            return;
        }

        _lastValidHitPoint = hitInfo.point;
        var position = hitInfo.point + DRAG_HEIGHT_ADDITION * hitInfo.normal;
        var rotation = Quaternion.FromToRotation(
            Vector3.up,
            hitInfo.normal
        );

        _draggingPart.transform.SetPositionAndRotation(position, rotation);
    }

    public void Start()
    {
        
    }

    public void End()
    {
        
    }

    public void StartAction()
    {
        _draggingPart = _raycaster.GetObject<AnimalPart>(_partsLayer, out var hit);

        _dragging = _draggingPart && _draggingPart.CanBeMoved && _hierarchy.GetChildrenCount(_draggingPart) == 0;

        if (!_dragging )
            return;

        _originalParent = _hierarchy.GetParent(_draggingPart);
        _originalPosition = _draggingPart.transform.position;
        _originalRotation = _draggingPart.transform.rotation;

        _children = _hierarchy.GetChildren(_draggingPart);

        _hierarchy.Remove(_draggingPart);
        _draggingPart.ToggleColliders(false);
    }

    public void EndAction()
    {
        if (!_dragging)
            return;

        var parent = _raycaster.GetObject<AnimalPart>(_lastValidHitPoint, _partsLayer, out var hitInfo);

        if(parent)
        {
            var position = hitInfo.point;
            var rotation = Quaternion.FromToRotation(
                Vector3.up,
                hitInfo.normal
            );

            _draggingPart.ToggleColliders(true);
            _draggingPart.transform.SetPositionAndRotation(position, rotation);
            _draggingPart.transform.SetParent(parent.transform, true);

            _hierarchy.Add(_draggingPart, parent, _children);

            if (!_validator.CanPlace(_draggingPart))
            {    
                ResetDrag();
            }
        }
        else
        {
            _draggingPart.ToggleColliders(true);
            ResetDrag();
        }

        _dragging = false;
    }

    private void ResetDrag()
    {
        _draggingPart.transform.SetPositionAndRotation(_originalPosition, _originalRotation);
        _draggingPart.transform.SetParent(_originalParent.transform, true);

        _hierarchy.Add(_draggingPart, _originalParent, _children);
    }
}