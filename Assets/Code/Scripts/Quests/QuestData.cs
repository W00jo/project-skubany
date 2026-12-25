using cherrydev;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestData", menuName = "Scriptable Objects/Bestiary & Quests/Quest Data")]
public class QuestData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string questId = "quest_potwor_1";
    [SerializeField] private string clientDisplayName = "Klient #1";
    [SerializeField] private MonsterData targetMonster;

    [Header("Evaluation Threshold")]
    [SerializeField] private bool overrideSuccessThreshold;
    [Range(0f, 100f)]
    [SerializeField] private float customSuccessThresholdPercent = 70f;

    [Header("Optional Dialogue Graph Override")]
    [Tooltip("Pozostaw puste, aby użyć wspólnego szablonowego grafu z ClientQueueManager.")]
    [SerializeField] private DialogNodeGraph customDialogGraphOverride;

    [Header("Greybox Client Visual")]
    [SerializeField] private Color npcTintColor = new(0.82f, 0.78f, 0.72f, 1f);

    public string QuestId => string.IsNullOrWhiteSpace(questId) ? name : questId;
    public string ClientDisplayName => string.IsNullOrWhiteSpace(clientDisplayName) ? "Klient" : clientDisplayName;
    public MonsterData TargetMonster => targetMonster;
    public DialogNodeGraph CustomDialogGraphOverride => customDialogGraphOverride;
    public Color NpcTintColor => npcTintColor;

    public float EffectiveSuccessThresholdPercent
    {
        get
        {
            if (overrideSuccessThreshold)
                return customSuccessThresholdPercent;

            return targetMonster != null ? targetMonster.SuccessThresholdPercent : 70f;
        }
    }
}
