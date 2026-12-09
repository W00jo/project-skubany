using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class AnimalMaker : MonoBehaviour
{
    [SerializeField] private PreviewController previewController;
    [SerializeField] private AnimalPartData currentPart;
    [SerializeField] private StateMachine stateMachine;
    [SerializeField] private LayerMask partLayer;

    private AddObjectState _addObjectState;


    private FreeformAttachment _attachment;
    private readonly Dictionary<AnimalPart, HashSet<AnimalPart>> _parts = new();

    private AnimalPartData _currentPart;
    private PartPlacementValidator _validator;

    private void Awake()
    {
        _attachment = new FreeformAttachment();
        _validator = new PartPlacementValidator(16, partLayer);

        _addObjectState = new AddObjectState(_validator, _attachment, previewController, partLayer, _parts);
    }

    private void Start()
    {
        previewController.Initialize(_attachment, _validator, partLayer);

        stateMachine.SwitchState(_addObjectState);
        
        _addObjectState.ChangeCurrentPart(currentPart);
    }

    public void DoAction()
    {
        if (stateMachine.CurrentState is IMakerState makerState)
            makerState.DoAction();
    }
}
