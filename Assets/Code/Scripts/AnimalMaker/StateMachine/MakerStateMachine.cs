using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum MakerState
{
    AddObject = 0,
    RemoveObject = 1
}

public class MakerStateMachine : AStateMachine
{
    [SerializeField] private TextMeshProUGUI stateName;

    public AddObjectState AddObjectState { get; private set; }
    public RemoveObjectState RemoveObjectState { get; private set; }

    public void Initialize(
        PartPlacementValidator validator, FreeformAttachment attachment, 
        PreviewController previewController, LayerMask partLayer, 
        Dictionary<AnimalPart, HashSet<AnimalPart>> parts)
    {
        AddObjectState = new AddObjectState(validator, attachment, previewController, partLayer, parts);
        RemoveObjectState = new RemoveObjectState(parts, partLayer);
    }


    public void SwitchToAddObject() => SwitchTo(MakerState.AddObject);
    public void SwitchToRemoveObject() => SwitchTo(MakerState.RemoveObject);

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
        }
    }
}
