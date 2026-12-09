using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public enum MakerState
{
    AddObject = 0,
    RemoveObject = 1
}

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PreviewController previewController;
    [SerializeField] private AnimalPart rootPart;
    [SerializeField] private AnimalPartData currentPart;
    [SerializeField] private StateMachine stateMachine;
    [SerializeField] private LayerMask partLayer;
    [SerializeField] private TextMeshProUGUI stateName;

    private AddObjectState _addObjectState;
    private RemoveObjectState _removeObjectState;

    private FreeformAttachment _attachment;
    private readonly Dictionary<AnimalPart, HashSet<AnimalPart>> _parts = new();

    private AnimalPartData _currentPart;
    private PartPlacementValidator _validator;

    private void Awake()
    {
        _attachment = new FreeformAttachment();
        _validator = new PartPlacementValidator(16, partLayer);

        _addObjectState = new AddObjectState(_validator, _attachment, previewController, partLayer, _parts);
        _removeObjectState = new RemoveObjectState(_parts, partLayer);
    }

    private void Start()
    {
        previewController.Initialize(_attachment, _validator, partLayer);
        _addObjectState.ChangeCurrentPart(currentPart);
        _addObjectState.ChangeRootPart(rootPart);

        SwitchTo(MakerState.AddObject);
    }

    public void DoAction()
    {
        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.DoAction();
    }

    public void SwitchToAddObject() => SwitchTo(MakerState.AddObject); 
    public void SwitchToRemoveObject() => SwitchTo(MakerState.RemoveObject); 

    public void SwitchTo(MakerState state)
    {
        stateName.text = $"Current state: {state}";
        
        switch(state)
        {
            case MakerState.AddObject:
                stateMachine.SwitchState(_addObjectState);
                break;
            case MakerState.RemoveObject:
                stateMachine.SwitchState(_removeObjectState);
                break;
        }
    }
}
