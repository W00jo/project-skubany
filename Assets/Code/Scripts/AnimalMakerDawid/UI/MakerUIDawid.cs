using UnityEngine;

public class MakerUIDawid : MonoBehaviour
{
    [SerializeField] private Color wrongPlacementColor;

    public void Initialize(MoveObjectStateDawid moveObjectState)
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
