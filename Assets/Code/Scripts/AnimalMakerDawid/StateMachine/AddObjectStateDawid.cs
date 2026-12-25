using System;
using UnityEngine;

public class AddObjectStateDawid : IState, IMakerState, IChangeRotationActionReceiver
{
    private AnimalPartData _currentPart;
    private AnimalPart _rootPart;
    private readonly PartPlacementValidator _validator;
    private readonly FreeformAttachmentDawid _attachment;
    private readonly PreviewControllerDawid _previewController;
    private readonly PlacementRules _placementRules;
    private readonly LayerMask _partLayer;
    private readonly PartsHierarchyDawid _parts;
    private float _angleOffset;

    public Action<AnimalPartData> OnPartPlaced;

    public AddObjectStateDawid(
        PartPlacementValidator validator,
        FreeformAttachmentDawid attachment,
        PreviewControllerDawid previewController,
        LayerMask partLayer,
        PartsHierarchyDawid parts,
        PlacementRules placementRules)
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

        if (_currentPart)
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
            _previewController.DoPing(PreviewControllerDawid.Ping.WrongPlacement);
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
            part.name = "Root";
            return;
        }

        part.name = $"P_{_parts.GetChildrenCount(parent)}-{parent.name}";
        part.DataReference = _currentPart;
    }
}
