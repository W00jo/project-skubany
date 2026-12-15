using UnityEngine;

[CreateAssetMenu(fileName = "Parts Bank", menuName = "Scriptable Objects /Parts Bank")]
public class PartsBank : ScriptableObject
{
    [field: SerializeField] public AnimalPartData[] Parts { get; private set; }
}
