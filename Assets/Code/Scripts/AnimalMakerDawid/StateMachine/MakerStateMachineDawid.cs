using System;
using TMPro;
using UnityEngine;

public class MakerStateMachineDawid : AStateMachine
{
    [SerializeField] private TextMeshProUGUI stateName;

    public IdleState IdleState { get; private set; }
    public AddObjectStateDawid AddObjectState { get; private set; }
    public RemoveObjectStateDawid RemoveObjectState { get; private set; }
    public MoveObjectStateDawid MoveObjectState { get; private set; }

    public void Initialize(
        ComponentRaycasterDawid raycaster,
        PartPlacementValidator validator,
        FreeformAttachmentDawid attachment,
        PreviewControllerDawid previewController,
        LayerMask partLayer,
        PartsHierarchyDawid hierarchy,
        PlacementRules placementRules)
    {
        IdleState = new IdleState();
        AddObjectState = new AddObjectStateDawid(validator, attachment, previewController, partLayer, hierarchy, placementRules);
        RemoveObjectState = new RemoveObjectStateDawid(hierarchy, partLayer);
        MoveObjectState = new MoveObjectStateDawid(raycaster, validator, hierarchy, partLayer, placementRules);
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
        if (stateName != null)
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
