using System;
using System.Collections;
using System.Collections.Generic;
using cherrydev;
using UnityEngine;

public class ClientQueueManager : MonoBehaviour
{
    public static ClientQueueManager Instance { get; private set; }

    [Header("NPC & Dialogue Template")]
    [SerializeField] private QuestNpcController npcPrefab;
    [SerializeField] private DialogNodeGraph defaultClientDialogGraph;
    [SerializeField] private BaitHoldController baitHoldController;

    [Header("Quest Pool (Loops Automatically)")]
    [SerializeField] private List<QuestData> questQueue = new();
    [SerializeField] private bool loopQueue = true;

    [Header("Waypoints: SpawnOutside -> Doorway -> ClientSpot -> ExitOutside")]
    [SerializeField] private Transform spawnOutsidePoint;
    [SerializeField] private Transform doorwayPoint;
    [SerializeField] private Transform clientSpotPoint;
    [SerializeField] private Transform exitOutsidePoint;

    [Header("Timing")]
    [SerializeField] private float initialSpawnDelay = 0.4f;
    [SerializeField] private float nextClientDelay = 1.5f;

    private int _currentIndex;
    private QuestNpcController _activeNpc;
    private Coroutine _spawnCoroutine;

    public QuestNpcController ActiveNpc => _activeNpc;
    public QuestData CurrentQuest => _activeNpc != null ? _activeNpc.QuestData : null;
    public int CurrentQueueIndex => _currentIndex;
    public IReadOnlyList<QuestData> QuestQueue => questQueue;

    public event Action<QuestNpcController> OnClientArrived;
    public event Action<QuestData, QuestOutcome> OnClientDeparted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[ClientQueueManager] Duplicate instance detected; replacing active singleton reference.");
        }

        Instance = this;
        ChoiceManager.ClearAllValues();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        if (baitHoldController == null)
        {
            baitHoldController = BaitHoldController.Instance != null
                ? BaitHoldController.Instance
                : FindFirstObjectByType<BaitHoldController>();
        }

        if (questQueue == null || questQueue.Count == 0)
        {
            Debug.LogWarning("[ClientQueueManager] Quest queue is empty; no clients will be spawned.");
            return;
        }

        if (npcPrefab == null)
        {
            Debug.LogWarning("[ClientQueueManager] Missing npcPrefab reference.");
            return;
        }

        ScheduleNextSpawn(initialSpawnDelay);
    }

    private void ScheduleNextSpawn(float delay)
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
        }

        _spawnCoroutine = StartCoroutine(SpawnNextClientRoutine(delay));
    }

    private IEnumerator SpawnNextClientRoutine(float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        _spawnCoroutine = null;
        SpawnCurrentClient();
    }

    private void SpawnCurrentClient()
    {
        if (questQueue == null || questQueue.Count == 0 || npcPrefab == null)
            return;

        if (_currentIndex >= questQueue.Count)
        {
            if (!loopQueue)
                return;

            _currentIndex = 0;
        }

        QuestData quest = questQueue[_currentIndex];
        Vector3 spawnPos = spawnOutsidePoint != null ? spawnOutsidePoint.position : transform.position;
        Quaternion spawnRot = spawnOutsidePoint != null ? spawnOutsidePoint.rotation : Quaternion.identity;

        _activeNpc = Instantiate(npcPrefab, spawnPos, spawnRot);
        _activeNpc.name = $"ClientNPC_{quest.ClientDisplayName}";

        var entryPath = new List<Transform>();
        if (doorwayPoint != null) entryPath.Add(doorwayPoint);
        if (clientSpotPoint != null) entryPath.Add(clientSpotPoint);

        var exitPath = new List<Transform>();
        if (doorwayPoint != null) exitPath.Add(doorwayPoint);
        if (exitOutsidePoint != null) exitPath.Add(exitOutsidePoint);

        _activeNpc.Initialize(
            quest,
            defaultClientDialogGraph,
            baitHoldController,
            exitPath,
            HandleClientArrived,
            HandleClientExited);

        Debug.Log($"[ClientQueueManager] Spawning client #{_currentIndex + 1}/{questQueue.Count}: '{quest.ClientDisplayName}' -> '{quest.TargetMonster?.MonsterName}'.");
        _activeNpc.BeginEntry(spawnOutsidePoint, entryPath);
    }

    private void HandleClientArrived(QuestNpcController npc)
    {
        OnClientArrived?.Invoke(npc);
    }

    private void HandleClientExited(QuestNpcController npc, QuestOutcome outcome)
    {
        QuestData finishedQuest = npc != null ? npc.QuestData : null;

        if (npc == _activeNpc)
        {
            _activeNpc = null;
        }

        if (npc != null)
        {
            Destroy(npc.gameObject);
        }

        OnClientDeparted?.Invoke(finishedQuest, outcome);

        _currentIndex++;
        if (_currentIndex >= questQueue.Count)
        {
            if (loopQueue)
            {
                _currentIndex = 0;
                Debug.Log("[ClientQueueManager] Reached end of queue; looping back to first client.");
            }
            else
            {
                Debug.Log("[ClientQueueManager] Queue completed.");
                return;
            }
        }

        ScheduleNextSpawn(nextClientDelay);
    }
}
