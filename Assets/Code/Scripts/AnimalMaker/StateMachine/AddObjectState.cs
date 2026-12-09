using System.Collections.Generic;
using System.Net.Mail;
using UnityEngine;
using UnityEngine.UIElements;

public class AddObjectState : IState, IMakerState
{
    private AnimalPartData _currentPart;
    private readonly PartPlacementValidator _validator;
    private readonly FreeformAttachment _attachment;
    private readonly PreviewController _previewController;
    private readonly LayerMask _partLayer;
    private readonly Dictionary<AnimalPart, HashSet<AnimalPart>> _parts;

    public AddObjectState(PartPlacementValidator validator, FreeformAttachment attachment, 
        PreviewController previewController, LayerMask partLayer,
        Dictionary<AnimalPart, HashSet<AnimalPart>> parts)
    {
        _validator = validator;
        _attachment = attachment;
        _previewController = previewController;
        _partLayer = partLayer;
        _parts = parts;
    }

    public void ChangeCurrentPart(AnimalPartData data)
    {
        _currentPart = data;

        _previewController.ChangePreviewMesh(data);
    }


    public void Start() { }

    public void Update() { }

    public void End() { }

    public void DoAction() => PlaceNewPart();

    public void PlaceNewPart()
    {
        if (_currentPart == null)
            return;

        _attachment.TryPlaceObject(_currentPart.Part, _partLayer, out var part, out var parent);

        if (!part)
            return;

        part.MeshRenderer.enabled = false;

        if (!_validator.CanPlace(part))
        {
            _previewController.DoPing(PreviewController.Ping.WrongPlacement);
            Object.Destroy(part.gameObject);
            return;
        }

        InitializeNewPart(part, parent);
    }

    private void InitializeNewPart(AnimalPart part, AnimalPart parent)
    {
        part.MeshRenderer.enabled = true;

        if (!parent)
        {
            _parts.Add(part, new HashSet<AnimalPart>());
            part.name = $"Part {_parts.Keys.Count}";
            return;
        }

        if (_parts.TryGetValue(parent, out var set))
        {
            set.Add(part);
        }
        else
        {
            _parts.Add(parent, new HashSet<AnimalPart>() { part });
        }
        part.name = $"P_{_parts[parent].Count}-{parent.name}";
    }

    
}
