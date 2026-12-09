using UnityEngine;

[CreateAssetMenu(fileName = "Animal Part", menuName = "Scriptable Objects /Animal Part")]
public class AnimalPartData : ScriptableObject
{
    [field: SerializeField] public AnimalPart Part;

    public GameObject Object => Part.gameObject;

}
