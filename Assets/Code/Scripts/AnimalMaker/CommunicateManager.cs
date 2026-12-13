using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommunicateManager : MonoBehaviour
{
    [SerializeField] private GameObject communicateObject;
    [SerializeField] private Image background;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI textMesh;

    public static CommunicateManager Instance { get; private set; }

    private Sequence _toggleSequence;

    private void Awake()
    {
        if (Instance)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void ToggleCommunicate(bool active)
    {
        _toggleSequence.Kill();
        _toggleSequence = DOTween.Sequence();
        _toggleSequence.Append(canvasGroup.DOFade(active ? 1 : 0, 0.5f));
        
        if(active)
        {
            var loop = DOTween.Sequence();

            loop.Append(canvasGroup.DOFade(0.5f, 0.75f));
            loop.Append(canvasGroup.DOFade(1, 0.75f));

            loop.SetLoops(-1, LoopType.Restart);

            _toggleSequence.Append(loop);
        }

        _toggleSequence.Play();
    }

    public void ShowCommunicate(string text, Color color)
    {
        textMesh.text = text;
        textMesh.color = color;

        var bgColor = color * 0.8f;
        bgColor.a = 0.5f;
        background.color = bgColor;

        ToggleCommunicate(true);
    }
}
