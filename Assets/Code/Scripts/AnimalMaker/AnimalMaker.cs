using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PreviewController previewController;
    [SerializeField] private PartsBankController partsBank;
    [SerializeField] private FiltersController filtersController;
    [SerializeField] private AnimalInfoController animalInfoController;
    [SerializeField] private PlacementRules placementRules;
    [SerializeField] private Transform rootParent;
    [SerializeField] private MakerUI uiController;
    [SerializeField] private AnimalPartData rootPart;
    [SerializeField] private AnimalPartData[] DEBUGpartsToAdd;
    [SerializeField] private MakerStateMachine stateMachine;
    [SerializeField] private LayerMask partLayer;
    [SerializeField] private float rotationValueModifier = 1;
    

    private FreeformAttachment _attachment;
    private PartPlacementValidator _validator;
    private ComponentRaycaster _raycaster;
    private readonly PartsHierarchy _hierarchy = new();
    private AnimalPart _root;

    private void Awake()
    {
        _raycaster = new ComponentRaycaster();
        _attachment = new FreeformAttachment(_raycaster);
        _validator = new PartPlacementValidator(16, partLayer);
    }

    private void Start()
    {
        _root = Instantiate(rootPart.Part, rootParent);
        _root.name = "Root";
        _root.DataReference = rootPart;
        _hierarchy.Add(_root, null);

        stateMachine.Initialize(_raycaster, _validator, _attachment, previewController, partLayer, _hierarchy, placementRules);
        previewController.Initialize(_attachment, _validator, partLayer);
        uiController.Initialize(stateMachine.MoveObjectState);
        filtersController.Initialize();
        partsBank.Initialize(filtersController.FilterData);

        foreach(var data in DEBUGpartsToAdd)
            partsBank.AddPart(data, 10);

        partsBank.OnPartDataSelected += OnPartDataSelected;
        stateMachine.AddObjectState.OnPartPlaced += OnPartAdded;
        stateMachine.RemoveObjectState.OnPartDestroyed += OnPartDestroyed;
        
        stateMachine.AddObjectState.ChangeRootPart(_root);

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

    public void ModifyRotation(float value) 
        => stateMachine.Dispatch<IChangeRotationActionReceiver>(receiver => receiver.ChangeRotation(rotationValueModifier * value));

    private void OnPartDataSelected(AnimalPartData partData)
    {
        stateMachine.AddObjectState.ChangeCurrentPart(partData);

        stateMachine.SwitchTo(partData == null ? MakerState.Idle : MakerState.AddObject);
    }

    private void OnPartAdded(AnimalPartData partData)
    {
        animalInfoController.AddInfo(partData.SpeciesPoints.ToDictionary());
        
        partsBank.DecreaseAmount(partData);
    }

    private void OnPartDestroyed(AnimalPart animalPart)
    {
        var data = partsBank.FindData(animalPart);
        
        partsBank.IncreaseAmount(partsBank.FindData(animalPart));

        animalInfoController.RemoveInfo(data.SpeciesPoints.ToDictionary());

        stateMachine.Dispatch<IPartDestroyedReceiver>(receiver => receiver.OnPartDestroyed(animalPart));
    }
}
