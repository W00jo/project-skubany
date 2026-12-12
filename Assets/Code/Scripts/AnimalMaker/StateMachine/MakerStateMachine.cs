using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum MakerState
{
    AddObject = 0,
    RemoveObject = 1,
    MoveObject = 2
}

public class MakerStateMachine : AStateMachine
{
    [SerializeField] private TextMeshProUGUI stateName;

    public AddObjectState AddObjectState { get; private set; }
    public RemoveObjectState RemoveObjectState { get; private set; }
    public MoveObjectState MoveObjectState{ get; private set; }

    public void Initialize(
        ComponentRaycaster raycaster, PartPlacementValidator validator, FreeformAttachment attachment, 
        PreviewController previewController, LayerMask partLayer, 
        PartsHierarchy hierarchy)
    {
        AddObjectState = new AddObjectState(validator, attachment, previewController, partLayer, hierarchy);
        RemoveObjectState = new RemoveObjectState(hierarchy, partLayer);
        MoveObjectState = new MoveObjectState(raycaster, validator, hierarchy, partLayer);
    }


    public void SwitchToAddObject() => SwitchTo(MakerState.AddObject);
    public void SwitchToRemoveObject() => SwitchTo(MakerState.RemoveObject);
    public void SwitchToMoveObject() => SwitchTo(MakerState.MoveObject);

    public void SwitchTo(MakerState state)
    {
        stateName.text = $"Current state: {state}";

        switch (state)
        {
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
