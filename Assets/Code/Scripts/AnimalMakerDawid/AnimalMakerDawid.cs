using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AnimalMakerDawid : MonoBehaviour
{
    [SerializeField] private PreviewControllerDawid previewController;
    [SerializeField] private PartsBankController partsBank;
    [SerializeField] private FiltersController filtersController;
    [SerializeField] private AnimalInfoControllerDawid animalInfoController;
    [SerializeField] private PlacementRules placementRules;
    [SerializeField] private Transform rootParent;
    [SerializeField] private MakerUIDawid uiController;
    [SerializeField] private AnimalPartData rootPart;
    [SerializeField] private AnimalPartData[] DEBUGpartsToAdd;
    [SerializeField] private MakerStateMachineDawid stateMachine;
    [SerializeField] private LayerMask partLayer;
    [SerializeField] private float rotationValueModifier = 1;

    private FreeformAttachmentDawid _attachment;
    private PartPlacementValidator _validator;
    private ComponentRaycasterDawid _raycaster;
    private readonly PartsHierarchyDawid _hierarchy = new();
    private AnimalPart _root;
    private Quaternion _initialRootParentRotation = Quaternion.identity;
    private EBaitFilling _currentFilling = EBaitFilling.None;

    public AnimalPart RootPart => _root;
    public EBaitFilling CurrentFilling => _currentFilling;

    public void SetBaitFilling(EBaitFilling filling)
    {
        _currentFilling = filling;
        if (_root != null)
        {
            BaitFillingCatalog.ApplyFillingVisualToRoot(_root, filling);
        }

        if (animalInfoController != null)
        {
            animalInfoController.SetFilling(filling);
        }
    }

    public int AttachedPartCount
    {
        get
        {
            if (_root == null) return 0;
            var all = _root.GetComponentsInChildren<AnimalPart>(true);
            return Mathf.Max(0, all.Length - 1);
        }
    }

    public List<AnimalPartData> CollectAssembledParts()
    {
        var result = new List<AnimalPartData>();
        if (_root == null)
            return result;

        var all = _root.GetComponentsInChildren<AnimalPart>(true);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].DataReference != null)
            {
                result.Add(all[i].DataReference);
            }
        }

        return result;
    }

    public void ResetWorkspace()
    {
        if (_root != null)
        {
            Destroy(_root.gameObject);
            _root = null;
        }

        _hierarchy.Clear();
        _currentFilling = EBaitFilling.None;
        if (animalInfoController != null)
            animalInfoController.ResetInfo();

        if (rootParent != null)
            rootParent.localRotation = _initialRootParentRotation;

        _root = Instantiate(rootPart.Part, rootParent);
        _root.name = "Root";
        _root.DataReference = rootPart;
        _hierarchy.Add(_root, null);
        BaitFillingCatalog.ApplyFillingVisualToRoot(_root, _currentFilling);

        if (stateMachine != null && stateMachine.AddObjectState != null)
        {
            stateMachine.AddObjectState.ChangeRootPart(_root);
            stateMachine.SwitchTo(MakerState.AddObject);
        }
    }

    private void Awake()
    {
        if (rootParent != null)
            _initialRootParentRotation = rootParent.localRotation;

        _raycaster = new ComponentRaycasterDawid();
        _attachment = new FreeformAttachmentDawid(_raycaster);
        _validator = new PartPlacementValidator(16, partLayer);
    }

    private void Start()
    {
        _root = Instantiate(rootPart.Part, rootParent);
        _root.name = "Root";
        _root.DataReference = rootPart;
        _hierarchy.Add(_root, null);

        if (_currentFilling != EBaitFilling.None)
        {
            BaitFillingCatalog.ApplyFillingVisualToRoot(_root, _currentFilling);
            if (animalInfoController != null)
                animalInfoController.SetFilling(_currentFilling);
        }

        stateMachine.Initialize(_raycaster, _validator, _attachment, previewController, partLayer, _hierarchy, placementRules);
        previewController.Initialize(_attachment, _validator, partLayer);
        uiController.Initialize(stateMachine.MoveObjectState);
        filtersController.Initialize();
        partsBank.Initialize(filtersController.FilterData);

        foreach (var data in DEBUGpartsToAdd)
            partsBank.AddPart(data, 10);

        partsBank.OnPartDataSelected += OnPartDataSelected;
        stateMachine.AddObjectState.OnPartPlaced += OnPartAdded;
        stateMachine.RemoveObjectState.OnPartDestroyed += OnPartDestroyed;

        stateMachine.AddObjectState.ChangeRootPart(_root);
        stateMachine.SwitchTo(MakerState.AddObject);
    }

    public void StartAction()
    {
        if (BestiaryUI.IsAnyOpen || WorkshopStationController.IsBaseSelectionOpen)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.StartAction();
    }

    public void EndAction()
    {
        if (BestiaryUI.IsAnyOpen || WorkshopStationController.IsBaseSelectionOpen)
            return;

        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.EndAction();
    }

    public void ModifyRotation(float value)
    {
        if (BestiaryUI.IsAnyOpen || WorkshopStationController.IsBaseSelectionOpen)
            return;

        stateMachine.Dispatch<IChangeRotationActionReceiver>(receiver => receiver.ChangeRotation(rotationValueModifier * value));
    }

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
        var data = animalPart != null && animalPart.DataReference != null
            ? animalPart.DataReference
            : partsBank.FindData(animalPart);

        if (data != null)
        {
            partsBank.AddPart(data, 1);
            animalInfoController.RemoveInfo(data.SpeciesPoints.ToDictionary());
        }

        stateMachine.Dispatch<IPartDestroyedReceiver>(receiver => receiver.OnPartDestroyed(animalPart));
    }
}
