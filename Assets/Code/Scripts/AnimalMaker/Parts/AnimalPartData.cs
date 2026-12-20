using UnityEngine;

[CreateAssetMenu(fileName = "Animal Part", menuName = "Scriptable Objects /Animal Part")]
public class AnimalPartData : ScriptableObject
{
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public EPartCategory Category { get; private set; }
    [field: SerializeField] public AnimalPart Part { get; private set; }
    [field: SerializeField] public SDictionary<EAnimalSpecies, int> SpeciesPoints { get; private set; }

    public GameObject Object => Part.gameObject;
}
