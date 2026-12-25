using System;
using System.Collections.Generic;
using UnityEngine;

public class MoveObjectStateDawid : IState, IMakerState, IChangeRotationActionReceiver, IPartDestroyedReceiver
{
    private const float DRAG_HEIGHT_ADDITION = 0.06f;
    private const int MAX_CHILDREN_ALLOWED = 0;

    private readonly ComponentRaycasterDawid _raycaster;
    private readonly PartPlacementValidator _validator;
    private readonly PartsHierarchyDawid _hierarchy;
    private readonly PlacementRules _placementRules;
    private readonly LayerMask _partsLayer;
    private readonly Dictionary<AnimalPart, float> _angleOffsets;

    private bool _dragging;
    private bool _canBePlaced;
    private Ray _lastValidRay;
    private IEnumerable<AnimalPart> _children;
    private AnimalPart _draggingPart;
    private AnimalPart _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private Plane _dragPlane;
    private float _currentAngleOffset;

    public event Action<bool> OnCanPlaceStateChanged;
    public event Action OnDragEnd;

    public MoveObjectStateDawid(
        ComponentRaycasterDawid raycaster,
        PartPlacementValidator validator,
        PartsHierarchyDawid hierarchy,
        LayerMask partsLayer,
        PlacementRules placementRules)
    {
        _angleOffsets = new Dictionary<AnimalPart, float>();
        _raycaster = raycaster;
        _validator = validator;
        _hierarchy = hierarchy;
        _placementRules = placementRules;
        _partsLayer = partsLayer;

        CreateNewPlane();
    }

    public void Start() { }

    public void End() { }

    public void Update()
    {
        if (!_dragging
            || (!_raycaster.CheckHitFromPlane(_dragPlane, _partsLayer, out var hitInfo) && !_raycaster.CheckHit(_partsLayer, out hitInfo)))
            return;

        _lastValidRay = new Ray(hitInfo.point + hitInfo.normal * 3, -hitInfo.normal);
        CheckIfCanBePlaced(hitInfo);
        ObjectPlacer.FromRaycastWithParent(_draggingPart.transform, hitInfo, DRAG_HEIGHT_ADDITION, _currentAngleOffset);
    }

    public void StartAction()
    {
        _draggingPart = _raycaster.GetObject<AnimalPart>(_partsLayer, out var hitInfo);
        _dragging = _draggingPart && _draggingPart.CanBeMoved && _hierarchy.GetChildrenCount(_draggingPart) <= MAX_CHILDREN_ALLOWED;

        if (!_dragging)
            return;

        GetOriginData();

        if (_angleOffsets.TryGetValue(_draggingPart, out var value))
        {
            _currentAngleOffset = value;
        }
        else
        {
            _angleOffsets.Add(_draggingPart, 0);
            _currentAngleOffset = 0;
        }

        _hierarchy.Remove(_draggingPart);
        _draggingPart.ToggleColliders(false);
    }

    public void EndAction()
    {
        if (!_dragging)
            return;

        var parent = _raycaster.GetObject<AnimalPart>(_lastValidRay, _partsLayer, out var hitInfo);

        _draggingPart.ToggleColliders(true);
        _angleOffsets[_draggingPart] = _currentAngleOffset;

        if (parent && _placementRules.ValidParentVategory(_draggingPart.DataReference.Category, parent))
        {
            PlacePart(hitInfo, parent, _currentAngleOffset);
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

    private void CheckIfCanBePlaced(RaycastHit hitInfo)
    {
        var canPlace = _validator.CanPlace(_draggingPart);
        var parent = _raycaster.GetObject<AnimalPart>(_lastValidRay, _partsLayer, out var hit);

        if (parent)
            canPlace &= _placementRules.ValidParentVategory(_draggingPart.DataReference.Category, parent);
        else
            canPlace = false;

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

    private void CreateNewPlane()
    {
        Vector3 rootPos = _hierarchy.Root != null ? _hierarchy.Root.transform.position : Vector3.zero;
        _dragPlane = _raycaster.CreatePlane(rootPos);
    }

    private void PlacePart(RaycastHit hitInfo, AnimalPart parent, float angleOffset)
    {
        ObjectPlacer.FromRaycast(_draggingPart.transform, hitInfo, rotationOffset: angleOffset);
        _draggingPart.transform.SetParent(parent.transform, true);
        _hierarchy.Add(_draggingPart, parent, _children);
    }

    public void ChangeRotation(float value)
    {
        _currentAngleOffset = (_currentAngleOffset + value) % 360;
    }

    public void OnPartDestroyed(AnimalPart animalPart)
    {
        _angleOffsets.Remove(animalPart);
    }
}
