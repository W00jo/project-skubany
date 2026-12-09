using UnityEngine;

public class PartPreview : MonoBehaviour
{
    [field: SerializeField] public MeshRenderer MeshRenderer { get; private set; }
    [field: SerializeField] public MeshFilter MeshFilter { get; private set; }
}
