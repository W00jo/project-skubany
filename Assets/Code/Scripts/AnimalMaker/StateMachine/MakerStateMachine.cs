using System;
using TMPro;
using UnityEngine;

public enum MakerState
{
    Idle = 0,
    AddObject = 1,
    RemoveObject = 2,
    MoveObject = 3
}

public class MakerStateMachine : AStateMachine
{
    [SerializeField] private TextMeshProUGUI stateName;

    public IdleState IdleState { get; private set; }
    public AddObjectState AddObjectState { get; private set; }
    public RemoveObjectState RemoveObjectState { get; private set; }
    public MoveObjectState MoveObjectState{ get; private set; }

    public void Initialize(
        ComponentRaycaster raycaster, PartPlacementValidator validator, FreeformAttachment attachment, 
        PreviewController previewController, LayerMask partLayer, 
        PartsHierarchy hierarchy, PlacementRules placementRules)
    {
        IdleState = new IdleState();
        AddObjectState = new AddObjectState(validator, attachment, previewController, partLayer, hierarchy, placementRules);
        RemoveObjectState = new RemoveObjectState(hierarchy, partLayer);
        MoveObjectState = new MoveObjectState(raycaster, validator, hierarchy, partLayer, placementRules);
    }

    public void Dispatch<T>(Action<T> callback) where T : class
    {
        if (CurrentState is T inputHandler)
            callback(inputHandler);
    }


    public void SwitchToAddObject() => SwitchTo(MakerState.AddObject);
    public void SwitchToRemoveObject() => SwitchTo(MakerState.RemoveObject);
    public void SwitchToMoveObject() => SwitchTo(MakerState.MoveObject);

    public void SwitchTo(MakerState state)
    {
        stateName.text = $"Current state: {state}";

        switch (state)
        {
            case MakerState.Idle:
                SwitchState(IdleState);
                break;
            case MakerState.AddObject:
                SwitchState(AddObjectState);
                break;
            case MakerState.RemoveObject:
                SwitchState(RemoveObjectState);
                break;
            case MakerState.MoveObject:
                SwitchState(MoveObjectState);
                break;
        }
    }
}
