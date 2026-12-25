using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Crosshair Data", menuName = "Scriptable Objects /Crosshair Data")]
public class CrosshairData : ScriptableObject
{
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private TableRow<InteractionTag, Sprite>[] data;

    public Sprite DefaultSprite => defaultSprite;

    public Sprite GetSprite(InteractionTag type)
    {
        if (data == null || data.Length == 0)
            return defaultSprite;

        return data.Any(d => d.key == type)
            ? data.First(d => d.key == type).value
            : defaultSprite;
    }
}
