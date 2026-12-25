using System;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;

public enum QuestOutcome
{
    None = 0,
    Succeeded = 1,
    Dismissed = 2
}

[RequireComponent(typeof(DialogBehaviour))]
[RequireComponent(typeof(DialogueInteractable))]
public class QuestNpcController : MonoBehaviour
{
    public const string ConditionHasBait = "Quest_HasBait";
    public const string ConditionEvalSuccess = "Quest_EvalSuccess";

    public const string TriggerEvaluateBait = "EvaluateBait";
    public const string TriggerCompleteQuest = "CompleteQuest";
    public const string TriggerDismissClient = "DismissClient";

    public enum NpcState
    {
        Idle = 0,
        Entering = 1,
        WaitingForPlayer = 2,
        Exiting = 3
    }

    [SerializeField] private DialogBehaviour dialogBehaviour;
    [SerializeField] private DialogueInteractable dialogueInteractable;
    [SerializeField] private Renderer bodyTintRenderer;

    private INpcMover _mover;
    private QuestData _questData;
    private BaitHoldController _baitHoldController;
    private IReadOnlyList<Transform> _exitPath;

    private Action<QuestNpcController> _onArrivedAtSpot;
    private Action<QuestNpcController, QuestOutcome> _onExited;

    private NpcState _state = NpcState.Idle;
    private QuestOutcome _pendingOutcome = QuestOutcome.None;
    private bool _shouldExitOnDialogEnd;
    private BaitEvaluationResult _lastEvaluation;

    public NpcState State => _state;
    public QuestData QuestData => _questData;
    public BaitEvaluationResult LastEvaluation => _lastEvaluation;
    public DialogBehaviour DialogBehaviour => dialogBehaviour;
    public DialogueInteractable DialogueInteractable => dialogueInteractable;

    private void Awake()
    {
        if (dialogBehaviour == null)
            dialogBehaviour = GetComponent<DialogBehaviour>();

        if (dialogueInteractable == null)
            dialogueInteractable = GetComponent<DialogueInteractable>();

        _mover = GetComponent<INpcMover>();
        if (_mover == null)
            _mover = gameObject.AddComponent<NpcWaypointMover>();

        if (bodyTintRenderer == null)
        {
            var body = transform.Find("VisualRoot/CylinderBody");
            if (body != null)
                bodyTintRenderer = body.GetComponent<Renderer>();
        }
    }

    private void OnEnable()
    {
        if (dialogueInteractable != null)
            dialogueInteractable.OnDialogueStarting += HandleDialogueStarting;

        if (dialogBehaviour != null)
        {
            dialogBehaviour.OnTriggerInvoked += HandleTriggerInvoked;
            dialogBehaviour.OnDialogFinished += HandleDialogFinished;
        }

        if (BaitHoldController.Instance != null)
        {
            BaitHoldController.Instance.OnHeldBaitChanged += HandleHeldBaitChanged;
        }
    }

    private void OnDisable()
    {
        if (dialogueInteractable != null)
            dialogueInteractable.OnDialogueStarting -= HandleDialogueStarting;

        if (dialogBehaviour != null)
        {
            dialogBehaviour.OnTriggerInvoked -= HandleTriggerInvoked;
            dialogBehaviour.OnDialogFinished -= HandleDialogFinished;
        }

        if (BaitHoldController.Instance != null)
        {
            BaitHoldController.Instance.OnHeldBaitChanged -= HandleHeldBaitChanged;
        }
    }

    private void HandleHeldBaitChanged(TestBaitInteractable _)
    {
        if (_state != NpcState.WaitingForPlayer || dialogBehaviour == null || !dialogBehaviour.IsDialogStarted)
            return;

        if (_baitHoldController == null)
            _baitHoldController = BaitHoldController.Instance;

        RefreshDialogueConditions();
        RefreshDialogueTokens();
        dialogBehaviour.RefreshActiveAnswers();
    }

    public void Initialize(
        QuestData questData,
        DialogNodeGraph defaultDialogGraph,
        BaitHoldController baitHoldController,
        IReadOnlyList<Transform> exitPath,
        Action<QuestNpcController> onArrivedAtSpot,
        Action<QuestNpcController, QuestOutcome> onExited)
    {
        _questData = questData;
        _baitHoldController = baitHoldController;
        _exitPath = exitPath;
        _onArrivedAtSpot = onArrivedAtSpot;
        _onExited = onExited;
        _pendingOutcome = QuestOutcome.None;
        _shouldExitOnDialogEnd = false;
        _state = NpcState.Idle;

        DialogNodeGraph resolvedGraph = questData != null && questData.CustomDialogGraphOverride != null
            ? questData.CustomDialogGraphOverride
            : defaultDialogGraph;

        string npcName = questData != null ? questData.ClientDisplayName : "Klient";
        if (dialogueInteractable != null)
        {
            dialogueInteractable.SetDialogueContext(resolvedGraph, npcName);
            dialogueInteractable.SetInteractionEnabled(false);
        }

        ApplyNpcTint(questData != null ? questData.NpcTintColor : Color.white);
        RefreshDialogueTokens();
    }

    public void BeginEntry(Transform spawnPoint, IReadOnlyList<Transform> entryPath)
    {
        if (spawnPoint != null)
        {
            _mover.TeleportTo(spawnPoint.position, spawnPoint.rotation);
        }

        _state = NpcState.Entering;
        if (dialogueInteractable != null)
        {
            dialogueInteractable.SetInteractionEnabled(false);
        }

        _mover.MoveAlongPath(entryPath, HandleArrivedAtClientSpot);
    }

    private void HandleArrivedAtClientSpot()
    {
        _state = NpcState.WaitingForPlayer;
        if (dialogueInteractable != null)
        {
            dialogueInteractable.SetInteractionEnabled(true);
        }

        string monsterName = _questData != null && _questData.TargetMonster != null
            ? _questData.TargetMonster.MonsterName
            : "Nieznany potwór";
        Debug.Log($"[QuestNpcController] Client '{_questData?.ClientDisplayName}' arrived for '{monsterName}'. Interaction enabled.");

        _onArrivedAtSpot?.Invoke(this);
    }

    private void HandleDialogueStarting(Transform playerTransform)
    {
        if (_baitHoldController == null && playerTransform != null)
            _baitHoldController = playerTransform.GetComponent<BaitHoldController>();

        if (_baitHoldController == null)
            _baitHoldController = BaitHoldController.Instance;

        RefreshDialogueConditions();
        RefreshDialogueTokens();
    }

    private void HandleTriggerInvoked(DialogTriggerEvent triggerEvent)
    {
        string triggerName = triggerEvent.triggerData.triggerName;
        if (string.IsNullOrWhiteSpace(triggerName))
            return;

        if (string.Equals(triggerName, TriggerEvaluateBait, StringComparison.OrdinalIgnoreCase))
        {
            EvaluateHeldBait();
        }
        else if (string.Equals(triggerName, TriggerCompleteQuest, StringComparison.OrdinalIgnoreCase))
        {
            _pendingOutcome = QuestOutcome.Succeeded;
            _shouldExitOnDialogEnd = true;
        }
        else if (string.Equals(triggerName, TriggerDismissClient, StringComparison.OrdinalIgnoreCase))
        {
            _pendingOutcome = QuestOutcome.Dismissed;
            _shouldExitOnDialogEnd = true;
        }
    }

    private void EvaluateHeldBait()
    {
        if (_baitHoldController == null)
            _baitHoldController = BaitHoldController.Instance;

        TestBaitInteractable heldBait = _baitHoldController != null ? _baitHoldController.HeldBait : null;
        MonsterData targetMonster = _questData != null ? _questData.TargetMonster : null;
        float threshold = _questData != null ? _questData.EffectiveSuccessThresholdPercent : 70f;

        _lastEvaluation = BaitEvaluator.Evaluate(targetMonster, heldBait, threshold);

        ChoiceManager.SetChoiceValue(ConditionEvalSuccess, _lastEvaluation.isSuccess ? 1 : 0);
        ChoiceManager.SetChoiceValue(ConditionHasBait, 0);

        if (_baitHoldController != null && heldBait != null)
        {
            _baitHoldController.ConsumeHeldBaitForDelivery();
        }

        if (_lastEvaluation.isSuccess)
        {
            _pendingOutcome = QuestOutcome.Succeeded;
            _shouldExitOnDialogEnd = true;
        }

        RefreshDialogueTokens();

        Debug.Log(
            $"[QuestNpcController] Evaluated bait '{heldBait?.DisplayName ?? "NONE"}' for '{targetMonster?.MonsterName ?? "NONE"}': " +
            $"{_lastEvaluation.matchPercentRounded}% (threshold {Mathf.RoundToInt(threshold)}%, success={_lastEvaluation.isSuccess}). Feedback: {_lastEvaluation.feedback}");
    }

    private void HandleDialogFinished()
    {
        if (_state != NpcState.WaitingForPlayer)
            return;

        if (_shouldExitOnDialogEnd)
        {
            BeginExit();
        }
    }

    public void BeginExit()
    {
        if (_state == NpcState.Exiting)
            return;

        _state = NpcState.Exiting;
        if (dialogueInteractable != null)
        {
            dialogueInteractable.SetInteractionEnabled(false);
        }

        Debug.Log($"[QuestNpcController] Client '{_questData?.ClientDisplayName}' leaving cottage (outcome={_pendingOutcome}).");
        _mover.MoveAlongPath(_exitPath, HandleFinishedExiting);
    }

    private void HandleFinishedExiting()
    {
        var outcome = _pendingOutcome;
        _onExited?.Invoke(this, outcome);
    }

    private void RefreshDialogueConditions()
    {
        bool hasBait = _baitHoldController != null && _baitHoldController.HasHeldBait;
        ChoiceManager.SetChoiceValue(ConditionHasBait, hasBait ? 1 : 0);
        ChoiceManager.SetChoiceValue(ConditionEvalSuccess, 0);
    }

    private void RefreshDialogueTokens()
    {
        if (dialogBehaviour == null)
            return;

        string npcName = _questData != null ? _questData.ClientDisplayName : "Klient";
        string monsterName = _questData != null && _questData.TargetMonster != null
            ? _questData.TargetMonster.MonsterName
            : "POTWÓR";
        int thresholdRounded = Mathf.RoundToInt(_questData != null ? _questData.EffectiveSuccessThresholdPercent : 70f);
        string heldBaitName = _baitHoldController != null && _baitHoldController.HasHeldBait
            ? _baitHoldController.HeldBait.DisplayName
            : "brak";

        dialogBehaviour.SetToken("NPC_NAME", npcName);
        dialogBehaviour.SetToken("MONSTER_NAME", monsterName);
        dialogBehaviour.SetToken("THRESHOLD", thresholdRounded.ToString());
        dialogBehaviour.SetToken("HELD_BAIT", heldBaitName);
        dialogBehaviour.SetToken("MATCH_PERCENT", _lastEvaluation.matchPercentRounded.ToString());
        dialogBehaviour.SetToken("FEEDBACK", string.IsNullOrWhiteSpace(_lastEvaluation.feedback)
            ? "brak uwag"
            : _lastEvaluation.feedback);
    }

    private void ApplyNpcTint(Color tint)
    {
        if (bodyTintRenderer == null)
            return;

        var mat = bodyTintRenderer.material;
        if (mat != null)
        {
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", tint);
            else if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", tint);
        }
    }
}
