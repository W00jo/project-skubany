using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PreviewController previewController;
    [SerializeField] private AnimalPart rootPart;
    [SerializeField] private AnimalPartData currentPart;
    [SerializeField] private MakerStateMachine stateMachine;
    [SerializeField] private LayerMask partLayer;
    

    private FreeformAttachment _attachment;
    private readonly Dictionary<AnimalPart, HashSet<AnimalPart>> _parts = new();

    private AnimalPartData _currentPart;
    private PartPlacementValidator _validator;

    private void Awake()
    {
        _attachment = new FreeformAttachment();
        _validator = new PartPlacementValidator(16, partLayer);
        
    }

    private void Start()
    {
        stateMachine.Initialize(_validator, _attachment, previewController, partLayer, _parts);
        previewController.Initialize(_attachment, _validator, partLayer);
        stateMachine.AddObjectState.ChangeCurrentPart(currentPart);
        stateMachine.AddObjectState.ChangeRootPart(rootPart);

        stateMachine.SwitchTo(MakerState.AddObject);
    }

    public void StartAction()
    {
        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.StartAction();
    }

    public void EndAction()
    {
        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.EndAction();
    }
}
