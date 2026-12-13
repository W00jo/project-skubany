using System;
using UnityEngine;

public class MakerUI : MonoBehaviour
{
    [SerializeField] private Color wrongPlacementColor;
    
    public void Initialize(MoveObjectState moveObjectState)
    {
        moveObjectState.OnCanPlaceStateChanged +=
            canBePlaced =>
            {
                if (canBePlaced)
                    CommunicateManager.Instance.ToggleCommunicate(false);
                else
                    CommunicateManager.Instance.ShowCommunicate("Cannot place here!", wrongPlacementColor);
            };
        moveObjectState.OnDragEnd += () => CommunicateManager.Instance.ToggleCommunicate(false);
    }
}
