using System;
using System.Collections.Generic;
using UnityEngine;

public class BestiaryManager : MonoBehaviour
{
    public static BestiaryManager Instance { get; private set; }

    [SerializeField] private BestiaryDatabase database;

    private readonly HashSet<string> _unlockedIds = new(StringComparer.OrdinalIgnoreCase);

    public BestiaryDatabase Database => database;
    public event Action<MonsterData> OnMonsterUnlocked;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[BestiaryManager] Duplicate instance detected; replacing active singleton reference.");
        }

        Instance = this;
        InitializeDefaultUnlocks();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void InitializeDefaultUnlocks()
    {
        _unlockedIds.Clear();

        if (database == null || database.Monsters == null)
            return;

        foreach (var monster in database.Monsters)
        {
            if (monster != null && monster.IsUnlockedByDefault)
            {
                _unlockedIds.Add(monster.Id);
            }
        }
    }

    public bool IsUnlocked(string id)
    {
        return !string.IsNullOrWhiteSpace(id) && _unlockedIds.Contains(id);
    }

    public bool UnlockMonster(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        if (!_unlockedIds.Add(id))
            return false;

        var monster = database != null ? database.GetById(id) : null;
        OnMonsterUnlocked?.Invoke(monster);
        return true;
    }

    public List<MonsterData> GetUnlockedMonsters()
    {
        var unlocked = new List<MonsterData>();
        if (database == null || database.Monsters == null)
            return unlocked;

        foreach (var monster in database.Monsters)
        {
            if (monster != null && _unlockedIds.Contains(monster.Id))
            {
                unlocked.Add(monster);
            }
        }

        return unlocked;
    }
}
