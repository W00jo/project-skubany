using System.Collections.Generic;
using UnityEngine;

public class BaitShowcase : MonoBehaviour, IInteractable, IInteractablePrompt
{
    public static BaitShowcase Instance { get; private set; }

    [SerializeField] private List<Transform> slots = new();
    [SerializeField] private string emptyPromptFormat = "[E] Odłóż do witryny: {0} ({1}/{2})";
    [SerializeField] private string fullPrompt = "Witryna jest pełna";

    private TestBaitInteractable[] _occupants;

    public int SlotCount => slots != null ? slots.Count : 0;

    public int OccupiedCount
    {
        get
        {
            EnsureArray();
            int count = 0;
            for (int i = 0; i < _occupants.Length; i++)
            {
                if (_occupants[i] != null) count++;
            }
            return count;
        }
    }

    public bool HasFreeSlot => FindFirstFreeSlotIndex() >= 0;

    public InteractionType Type => InteractionType.Short;
    public InteractionTag Tag => InteractionTag.Default;

    public bool CanInteract => !BestiaryUI.IsAnyOpen &&
                               (ShopModeManager.Instance == null ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.FreeRoam ||
                                ShopModeManager.Instance.CurrentMode == ShopGameplayMode.CounterStation) &&
                               BaitHoldController.Instance != null &&
                               BaitHoldController.Instance.HasHeldBait;

    public string PromptText
    {
        get
        {
            if (!HasFreeSlot)
                return fullPrompt;

            string baitName = BaitHoldController.Instance != null && BaitHoldController.Instance.HasHeldBait
                ? BaitHoldController.Instance.HeldBait.DisplayName
                : "przynętę";
            return string.Format(emptyPromptFormat, baitName, OccupiedCount, SlotCount);
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[BaitShowcase] Duplicate instance detected; replacing singleton.");
        }

        Instance = this;
        EnsureArray();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void BeginInteraction(InteractionContext context)
    {
        if (!CanInteract)
            return;

        var holdController = BaitHoldController.Instance;
        if (holdController == null || !holdController.HasHeldBait)
            return;

        holdController.TryPlaceHeldBaitInShowcase(this);
    }

    public void InteractionUpdate(InteractionContext context) { }
    public void EndInteraction() { }

    public int FindFirstFreeSlotIndex()
    {
        EnsureArray();
        for (int i = 0; i < _occupants.Length; i++)
        {
            if (_occupants[i] == null)
                return i;
        }
        return -1;
    }

    public bool TryPlaceBait(TestBaitInteractable bait, int preferredSlotIndex = -1)
    {
        if (bait == null)
            return false;

        EnsureArray();

        // If already in a slot here, release it first
        ReleaseBait(bait);

        int slotIndex = (preferredSlotIndex >= 0 && preferredSlotIndex < _occupants.Length && _occupants[preferredSlotIndex] == null)
            ? preferredSlotIndex
            : FindFirstFreeSlotIndex();

        if (slotIndex < 0)
            return false;

        Transform slotTransform = slots[slotIndex];
        _occupants[slotIndex] = bait;
        bait.AssignToShowcaseSlot(this, slotIndex, slotTransform);
        Debug.Log($"[BaitShowcase] Placed '{bait.DisplayName}' into showcase slot #{slotIndex + 1}/{_occupants.Length}.");
        return true;
    }

    public void ReleaseBait(TestBaitInteractable bait)
    {
        if (bait == null)
            return;

        EnsureArray();
        for (int i = 0; i < _occupants.Length; i++)
        {
            if (_occupants[i] == bait)
            {
                _occupants[i] = null;
                bait.ClearShowcaseAssignment();
                return;
            }
        }
    }

    public int GetSlotIndexOf(TestBaitInteractable bait)
    {
        if (bait == null) return -1;
        EnsureArray();
        for (int i = 0; i < _occupants.Length; i++)
        {
            if (_occupants[i] == bait) return i;
        }
        return -1;
    }

    private void EnsureArray()
    {
        int count = slots != null ? slots.Count : 0;
        if (_occupants == null || _occupants.Length != count)
        {
            _occupants = new TestBaitInteractable[count];
        }
    }
}
