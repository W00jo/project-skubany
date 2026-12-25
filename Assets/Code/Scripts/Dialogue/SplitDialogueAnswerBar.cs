using System.Collections.Generic;
using cherrydev;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SplitDialogueAnswerBar : MonoBehaviour
{
    public static bool IsActiveInstance => Instance != null && Instance.isActiveAndEnabled;
    public static SplitDialogueAnswerBar Instance { get; private set; }

    [Header("References")]
    [SerializeField] private GameObject barRoot;
    [SerializeField] private GameObject continueRow;
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI continueButtonLabel;
    [SerializeField] private Transform answersContainer;
    [SerializeField] private TMP_FontAsset fontAsset;

    [Header("Button Styling")]
    [SerializeField] private Color answerNormalColor = new(0.14f, 0.16f, 0.21f, 0.96f);
    [SerializeField] private Color answerHoverColor = new(0.24f, 0.30f, 0.39f, 1f);
    [SerializeField] private Color answerKeyColor = new(0.95f, 0.79f, 0.45f, 1f);

    private DialogBehaviour _boundBehaviour;
    private bool _hasActiveContent;
    private bool _temporarilyHidden;

    public void SetTemporarilyHidden(bool hidden)
    {
        if (_temporarilyHidden == hidden)
            return;

        _temporarilyHidden = hidden;
        if (barRoot != null)
        {
            barRoot.SetActive(_hasActiveContent && !_temporarilyHidden);
        }
    }

    private void Awake()
    {
        Instance = this;

        if (continueButton != null)
            continueButton.onClick.AddListener(HandleContinueClicked);

        HideImmediate();
    }

    private void OnDestroy()
    {
        Unbind();

        if (continueButton != null)
            continueButton.onClick.RemoveListener(HandleContinueClicked);

        if (Instance == this)
            Instance = null;
    }

    public void Bind(DialogBehaviour behaviour)
    {
        if (_boundBehaviour == behaviour)
            return;

        Unbind();
        _boundBehaviour = behaviour;

        if (_boundBehaviour == null)
            return;

        _boundBehaviour.OnDialogStarted += HandleDialogStarted;
        _boundBehaviour.OnDialogFinished += HandleDialogFinished;
        _boundBehaviour.OnSentenceNodeActive += HandleSentenceActive;
        _boundBehaviour.OnSentenceCompleted += HandleSentenceCompleted;
        _boundBehaviour.OnAnswersDisplayed += HandleAnswersDisplayed;
    }

    public void Unbind()
    {
        if (_boundBehaviour != null)
        {
            _boundBehaviour.OnDialogStarted -= HandleDialogStarted;
            _boundBehaviour.OnDialogFinished -= HandleDialogFinished;
            _boundBehaviour.OnSentenceNodeActive -= HandleSentenceActive;
            _boundBehaviour.OnSentenceCompleted -= HandleSentenceCompleted;
            _boundBehaviour.OnAnswersDisplayed -= HandleAnswersDisplayed;
            _boundBehaviour = null;
        }

        HideImmediate();
    }

    private void HandleDialogStarted()
    {
        _hasActiveContent = true;
        if (barRoot != null)
            barRoot.SetActive(!_temporarilyHidden);
    }

    private void HandleDialogFinished()
    {
        HideImmediate();
    }

    private void HandleSentenceActive()
    {
        _hasActiveContent = true;
        if (barRoot != null) barRoot.SetActive(!_temporarilyHidden);
        ClearAnswers();
        if (answersContainer != null) answersContainer.gameObject.SetActive(false);

        if (continueRow != null) continueRow.SetActive(true);
        if (continueButtonLabel != null)
            continueButtonLabel.text = "[E / Spacja / Klik] Pomiń tekst";
    }

    private void HandleSentenceCompleted()
    {
        if (continueRow != null) continueRow.SetActive(true);
        if (continueButtonLabel != null)
            continueButtonLabel.text = "[E / Spacja / Klik] Dalej";
    }

    private void HandleAnswersDisplayed(IReadOnlyList<string> answers)
    {
        _hasActiveContent = true;
        if (barRoot != null) barRoot.SetActive(!_temporarilyHidden);
        if (continueRow != null) continueRow.SetActive(false);

        ClearAnswers();
        if (answersContainer == null)
            return;

        answersContainer.gameObject.SetActive(true);

        string keyHex = ColorUtility.ToHtmlStringRGB(answerKeyColor);

        for (int i = 0; i < answers.Count; i++)
        {
            int capturedIndex = i;
            CreateAnswerButton($"<color=#{keyHex}><b>[{i + 1}]</b></color>  {answers[i]}", () =>
            {
                if (_boundBehaviour != null)
                {
                    _boundBehaviour.SelectAnswer(capturedIndex);
                }
            });
        }
    }

    private void HandleContinueClicked()
    {
        if (_boundBehaviour != null && !BestiaryUI.IsAnyOpen)
        {
            _boundBehaviour.RequestAdvanceOrSkip();
        }
    }

    private void CreateAnswerButton(string richText, UnityEngine.Events.UnityAction onClick)
    {
        var btnGo = new GameObject("AnswerButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
        btnGo.transform.SetParent(answersContainer, false);

        var le = btnGo.GetComponent<LayoutElement>();
        le.minHeight = 42f;
        le.preferredHeight = 42f;
        le.flexibleWidth = 1f;

        var img = btnGo.GetComponent<Image>();
        img.color = answerNormalColor;

        var outline = btnGo.AddComponent<Outline>();
        outline.effectColor = new Color(0.32f, 0.38f, 0.48f, 0.65f);
        outline.effectDistance = new Vector2(1f, -1f);

        var btn = btnGo.GetComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.35f, 1.38f, 1.45f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.9f, 1f);
        colors.selectedColor = Color.white;
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        var textGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(btnGo.transform, false);
        var rect = textGo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(18f, 4f);
        rect.offsetMax = new Vector2(-16f, -4f);

        var tmp = textGo.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) tmp.font = fontAsset;
        tmp.text = richText;
        tmp.fontSize = 18f;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.color = new Color(0.94f, 0.95f, 0.98f, 1f);
        tmp.raycastTarget = false;
    }

    private void ClearAnswers()
    {
        if (answersContainer == null)
            return;

        for (int i = answersContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(answersContainer.GetChild(i).gameObject);
        }
    }

    public void HideImmediate()
    {
        _hasActiveContent = false;
        ClearAnswers();
        if (continueRow != null) continueRow.SetActive(false);
        if (answersContainer != null) answersContainer.gameObject.SetActive(false);
        if (barRoot != null) barRoot.SetActive(false);
    }
}
