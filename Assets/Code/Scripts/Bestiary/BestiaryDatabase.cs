using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BestiaryDatabase", menuName = "Scriptable Objects/Bestiary & Quests/Bestiary Database")]
public class BestiaryDatabase : ScriptableObject
{
    [SerializeField] private List<MonsterData> monsters = new();

    public IReadOnlyList<MonsterData> Monsters => monsters;

    public MonsterData GetById(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || monsters == null)
            return null;

        for (int i = 0; i < monsters.Count; i++)
        {
            var monster = monsters[i];
            if (monster != null && string.Equals(monster.Id, id, System.StringComparison.OrdinalIgnoreCase))
            {
                return monster;
            }
        }

        return null;
    }
}
