using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PartPreview partPreview;
    [SerializeField] private AnimalPartData currentPart;
    [SerializeField] private LayerMask partLayer;

    private FreeformAttachment _attachment;
    private readonly Dictionary<AnimalPart, List<AnimalPart>> _partsHierarchy = new();

    private AnimalPartData _currentPart;

    private int c = 0;

    private void Awake()
    {
        _attachment = new FreeformAttachment();
    }

    private void Start()
    {
        ChangePartData(currentPart);
    }

    private void Update()
    {
        if(_attachment.CheckPlacement(partLayer, out var position, out var rotation))
        {
            partPreview.gameObject.SetActive(true);
            partPreview.transform.SetPositionAndRotation(position, rotation);
        }
        else
        {
            partPreview.gameObject.SetActive(false);
        }
    }

    public void PlaceNewPart()
    {
        if (_currentPart == null)
            return;
        
        var part = _attachment.TryPlaceObject(_currentPart.Part, partLayer);

        if (!part)
            return;

        if (PartPlacementValidator.CanPlace(part))
        {
            part.name = $"Part {c++}";
        }
        else
        {
            Destroy(part.gameObject);
        }
    }

    public void ChangePartData(AnimalPartData data)
    {
        _currentPart = data;

        partPreview.MeshFilter.mesh = data.Part.MeshFilter.sharedMesh;

        partPreview.MeshFilter.transform.localScale = data.Part.MeshFilter.transform.localScale;
        partPreview.MeshFilter.transform.localPosition = data.Part.MeshFilter.transform.localPosition;
    }
}
