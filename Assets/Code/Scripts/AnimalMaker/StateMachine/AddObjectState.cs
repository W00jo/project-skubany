using System;
using UnityEngine;

public class AddObjectState : IState, IMakerState, IChangeRotationActionReceiver
{
    private const string ROTATE_ACTION_NAME = "Rotate Part";
    
    private AnimalPartData _currentPart;
    private AnimalPart _rootPart;
    private readonly PartPlacementValidator _validator;
    private readonly FreeformAttachment _attachment;
    private readonly PreviewController _previewController;
    private readonly PlacementRules _placementRules;
    private readonly LayerMask _partLayer;
    private readonly PartsHierarchy _parts;
    private float _angleOffset;

    public Action<AnimalPartData> OnPartPlaced;

    public AddObjectState(PartPlacementValidator validator, FreeformAttachment attachment, 
        PreviewController previewController, LayerMask partLayer,
        PartsHierarchy parts, PlacementRules placementRules)
    {
        _validator = validator;
        _attachment = attachment;
        _previewController = previewController;
        _partLayer = partLayer;
        _parts = parts;
        _placementRules = placementRules;
    }

    public void Start()
    {
        if (_currentPart)
            _previewController.ToggleVisibility(true);
    }

    public void Update() { }

    public void End()
    {
        _previewController.ToggleVisibility(false);
    }


    public void StartAction() => PlaceNewPart();
    public void EndAction() { }


    public void ChangeCurrentPart(AnimalPartData data)
    {
        _angleOffset = 0;
        _currentPart = data;

        if(_currentPart)
            _previewController.ChangePreviewMesh(data);
    }

    public void ChangeRootPart(AnimalPart part)
    {
        _rootPart = part;
    }

    public void ChangeRotation(float value)
    {
        _angleOffset = (_angleOffset + value) % 360;
        _previewController.AngleOffset = _angleOffset;
    }

    public void PlaceNewPart()
    {
        if (_currentPart == null)
            return;

        _attachment.TryPlaceObject(_currentPart.Part, _partLayer, _angleOffset, out var part, out var parent);

        if (!part)
            return;

        part.ToggleMeshRenderers(false);

        if (!_validator.CanPlace(part) || !_placementRules.ValidParentVategory(_currentPart.Category, parent))
        {
            _previewController.DoPing(PreviewController.Ping.WrongPlacement);
            UnityEngine.Object.Destroy(part.gameObject);
            return;
        }

        OnPartPlaced?.Invoke(_currentPart);
        InitializeNewPart(part, parent);
    }

    private void InitializeNewPart(AnimalPart part, AnimalPart parent)
    {
        part.ToggleMeshRenderers(true);

        _parts.Add(part, parent);

        if (!parent)
        {
            part.name = $"Root";
            return;
        }

        part.name = $"P_{_parts.GetChildrenCount(parent)}-{parent.name}";
        part.DataReference = _currentPart;
    }
}
