using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PreviewController previewController;
    [SerializeField] private MakerUI uiController;
    [SerializeField] private AnimalPart rootPart;
    [SerializeField] private AnimalPartData currentPart;
    [SerializeField] private MakerStateMachine stateMachine;
    [SerializeField] private LayerMask partLayer;
    

    private FreeformAttachment _attachment;
    private PartPlacementValidator _validator;
    private ComponentRaycaster _raycaster;
    private readonly PartsHierarchy _hierarchy = new();

    private AnimalPartData _currentPart;

    private void Awake()
    {
        _raycaster = new ComponentRaycaster();
        _attachment = new FreeformAttachment(_raycaster);
        _validator = new PartPlacementValidator(16, partLayer);

        _hierarchy.Add(rootPart, null);
    }

    private void Start()
    {
        stateMachine.Initialize(_raycaster, _validator, _attachment, previewController, partLayer, _hierarchy);
        previewController.Initialize(_attachment, _validator, partLayer);
        uiController.Initialize(stateMachine.MoveObjectState);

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
