using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class MoveObjectState : IState, IMakerState, IChangeRotationActionReceiver
{
    private const float DRAG_HEIGHT_ADDITION = 0.06f;
    
    private readonly ComponentRaycaster _raycaster;
    private readonly PartPlacementValidator _validator;
    private readonly PartsHierarchy _hierarchy;
    private readonly LayerMask _partsLayer;

    private bool _dragging;
    private bool _canBePlaced;
    private Vector3 _lastValidHitPoint;
    private IEnumerable<AnimalPart> _children;
    private AnimalPart _draggingPart;
    private AnimalPart _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private float _angleOffset;

    public event Action<bool> OnCanPlaceStateChanged;
    public event Action OnDragEnd;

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

        ObjectPlacer.FromRaycastWithParent(_draggingPart.transform, hitInfo, DRAG_HEIGHT_ADDITION);
        CheckIfCanBePlaced();
    }

    public void Start() { }

    public void End() { }

    public void StartAction()
    {
        _draggingPart = _raycaster.GetObject<AnimalPart>(_partsLayer, out var hitInfo);
        _dragging = _draggingPart && _draggingPart.CanBeMoved && _hierarchy.GetChildrenCount(_draggingPart) == 0;

        if (!_dragging)
            return;

        GetOriginData();

        var surfaceRotation = Quaternion.FromToRotation(Vector3.up, hitInfo.normal);

        _hierarchy.Remove(_draggingPart);
        _draggingPart.ToggleColliders(false);
    }

    public void EndAction()
    {
        if (!_dragging)
            return;

        var parent = _raycaster.GetObject<AnimalPart>(_lastValidHitPoint, _partsLayer, out var hitInfo);

        _draggingPart.ToggleColliders(true);

        if(false && parent)
        {
            PlacePart(hitInfo, parent);

            if (!_validator.CanPlace(_draggingPart))
            {    
                ResetDrag();
            }
        }
        else
        {
            ResetDrag();
        }

        _dragging = false;
        OnDragEnd?.Invoke();
    }

    private void ResetDrag()
    {
        _draggingPart.transform.SetPositionAndRotation(_originalPosition, _originalRotation);
        _draggingPart.transform.SetParent(_originalParent.transform, true);

        _hierarchy.Add(_draggingPart, _originalParent, _children);
    }

    private void CheckIfCanBePlaced()
    {
        var canPlace = _validator.CanPlace(_draggingPart);

        if (canPlace != _canBePlaced)
        {
            _canBePlaced = canPlace;
            OnCanPlaceStateChanged?.Invoke(_canBePlaced);
        }
    }

    private void GetOriginData()
    {
        _originalParent = _hierarchy.GetParent(_draggingPart);
        _originalPosition = _draggingPart.transform.position;
        _originalRotation = _draggingPart.transform.rotation;

        _children = _hierarchy.GetChildren(_draggingPart);
    }

    private void PlacePart(RaycastHit hitInfo, AnimalPart parent)
    {
        ObjectPlacer.FromRaycast(_draggingPart.transform, hitInfo);

        _draggingPart.transform.SetParent(parent.transform, true);

        _hierarchy.Add(_draggingPart, parent, _children);
    }

    public void ChangeRotation(float value)
    {
        _angleOffset = (_angleOffset + value) % 360;
    }
}