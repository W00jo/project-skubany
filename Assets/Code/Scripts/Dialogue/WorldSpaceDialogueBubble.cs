using System.Collections.Generic;
using System.Text;
using cherrydev;
using TMPro;
using UnityEngine;

public class WorldSpaceDialogueBubble : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogBehaviour dialogBehaviour;
    [SerializeField] private GameObject bubbleRoot;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI sentenceText;
    [SerializeField] private GameObject answersContainer;
    [SerializeField] private TextMeshProUGUI answersListText;
    [SerializeField] private TextMeshProUGUI hintText;

    [Header("Billboard Settings")]
    [SerializeField] private bool lockVerticalTilt = true;
    [SerializeField] private float billboardSmoothSpeed = 14f;

    [Header("Hints")]
    [SerializeField] private string skipHint = "[E / Spacja] Pomiń";
    [SerializeField] private string nextHint = "[E / Spacja] Dalej";
    [SerializeField] private string answerHintFormat = "[1–{0}] Wybierz odpowiedź";

    [Header("Split-Dialogue Position Offset")]
    [SerializeField] private Vector3 splitDialogueLocalPosition = new(-0.92f, 1.82f, 0f);

    private Camera _cachedCamera;
    private bool _isVisible;
    private Vector3 _defaultLocalPosition;
    private bool _capturedDefaultLocalPos;

    private void Awake()
    {
        _defaultLocalPosition = transform.localPosition;
        _capturedDefaultLocalPos = true;
        HideImmediate();
    }

    private void OnEnable()
    {
        if (dialogBehaviour == null)
        {
            dialogBehaviour = GetComponentInParent<DialogBehaviour>();
        }

        if (dialogBehaviour == null)
        {
            return;
        }

        dialogBehaviour.OnDialogStarted += HandleDialogStarted;
        dialogBehaviour.OnDialogFinished += HandleDialogFinished;
        dialogBehaviour.OnSentenceNodeActive += HandleSentenceNodeActive;
        dialogBehaviour.OnSentenceNodeActiveWithParameter += HandleSentenceSetup;
        dialogBehaviour.OnDialogTextCharWrote += HandleCharWrote;
        dialogBehaviour.OnDialogTextSkipped += HandleTextSkipped;
        dialogBehaviour.OnSentenceCompleted += HandleSentenceCompleted;
        dialogBehaviour.OnAnswersDisplayed += HandleAnswersDisplayed;
    }

    private void OnDisable()
    {
        if (dialogBehaviour == null)
        {
            return;
        }

        dialogBehaviour.OnDialogStarted -= HandleDialogStarted;
        dialogBehaviour.OnDialogFinished -= HandleDialogFinished;
        dialogBehaviour.OnSentenceNodeActive -= HandleSentenceNodeActive;
        dialogBehaviour.OnSentenceNodeActiveWithParameter -= HandleSentenceSetup;
        dialogBehaviour.OnDialogTextCharWrote -= HandleCharWrote;
        dialogBehaviour.OnDialogTextSkipped -= HandleTextSkipped;
        dialogBehaviour.OnSentenceCompleted -= HandleSentenceCompleted;
        dialogBehaviour.OnAnswersDisplayed -= HandleAnswersDisplayed;
    }

    private void LateUpdate()
    {
        if (!_isVisible)
        {
            return;
        }

        UpdateBillboard(smooth: true);
    }

    public void BindDialogBehaviour(DialogBehaviour behaviour)
    {
        if (dialogBehaviour == behaviour)
        {
            return;
        }

        bool wasEnabled = enabled;
        if (wasEnabled)
        {
            OnDisable();
        }

        dialogBehaviour = behaviour;

        if (wasEnabled)
        {
            OnEnable();
        }
    }

    private void HandleDialogStarted()
    {
        if (_capturedDefaultLocalPos)
        {
            transform.localPosition = SplitDialogueAnswerBar.IsActiveInstance
                ? splitDialogueLocalPosition
                : _defaultLocalPosition;
        }

        Show();
        UpdateBillboard(smooth: false);
    }

    private void HandleDialogFinished()
    {
        HideImmediate();
    }

    private void HandleSentenceNodeActive()
    {
        Show();

        if (answersContainer != null)
        {
            answersContainer.SetActive(false);
        }

        if (sentenceText != null)
        {
            sentenceText.gameObject.SetActive(true);
            sentenceText.maxVisibleCharacters = 0;
        }

        if (hintText != null)
        {
            hintText.text = skipHint;
        }
    }

    private void HandleSentenceSetup(string speakerName, string text, Sprite _)
    {
        if (speakerNameText != null)
        {
            speakerNameText.text = string.IsNullOrWhiteSpace(speakerName) ? "..." : speakerName;
        }

        if (sentenceText != null)
        {
            sentenceText.text = text ?? string.Empty;
            sentenceText.maxVisibleCharacters = 0;
        }
    }

    private void HandleCharWrote()
    {
        if (sentenceText != null)
        {
            sentenceText.maxVisibleCharacters++;
        }
    }

    private void HandleTextSkipped(string fullText)
    {
        if (sentenceText != null)
        {
            sentenceText.maxVisibleCharacters = fullText?.Length ?? int.MaxValue;
        }
    }

    private void HandleSentenceCompleted()
    {
        if (hintText != null)
        {
            hintText.text = nextHint;
        }
    }

    private void HandleAnswersDisplayed(IReadOnlyList<string> answers)
    {
        Show();

        if (SplitDialogueAnswerBar.IsActiveInstance)
        {
            if (answersContainer != null)
            {
                answersContainer.SetActive(false);
            }

            if (sentenceText != null)
            {
                sentenceText.gameObject.SetActive(true);
            }

            if (hintText != null)
            {
                hintText.text = answers.Count == 1
                    ? "[1 / Klik na dole] Wybierz odpowiedź"
                    : $"[1–{answers.Count} / Klik na dole] Wybierz odpowiedź";
            }

            return;
        }

        if (sentenceText != null)
        {
            sentenceText.gameObject.SetActive(false);
        }

        if (speakerNameText != null)
        {
            speakerNameText.text = "Twoja odpowiedź";
        }

        if (answersContainer != null)
        {
            answersContainer.SetActive(true);
        }

        if (answersListText != null)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < answers.Count; i++)
            {
                if (i > 0)
                {
                    sb.AppendLine();
                }

                sb.Append($"<color=#F2C97D><b>[{i + 1}]</b></color> {answers[i]}");
            }

            answersListText.text = sb.ToString();
        }

        if (hintText != null)
        {
            hintText.text = answers.Count == 1
                ? "[1] Wybierz odpowiedź"
                : string.Format(answerHintFormat, answers.Count);
        }
    }

    private void Show()
    {
        _isVisible = true;
        if (bubbleRoot != null)
        {
            bubbleRoot.SetActive(true);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void HideImmediate()
    {
        _isVisible = false;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (answersContainer != null)
        {
            answersContainer.SetActive(false);
        }

        if (bubbleRoot != null)
        {
            bubbleRoot.SetActive(false);
        }
    }

    private void UpdateBillboard(bool smooth)
    {
        if (_cachedCamera == null)
        {
            _cachedCamera = Camera.main;
        }

        if (_cachedCamera == null)
        {
            return;
        }

        Quaternion targetRotation;
        if (SplitDialogueAnswerBar.IsActiveInstance)
        {
            // Keep the textbox perfectly straight & parallel to the camera plane (no perspective skew!)
            targetRotation = _cachedCamera.transform.rotation;
        }
        else
        {
            Vector3 flatForward = _cachedCamera.transform.forward;
            if (lockVerticalTilt)
            {
                flatForward.y = 0f;
            }

            if (flatForward.sqrMagnitude < 0.0001f)
            {
                return;
            }

            targetRotation = Quaternion.LookRotation(flatForward.normalized, Vector3.up);
        }

        if (smooth && billboardSmoothSpeed > 0f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * billboardSmoothSpeed);
        }
        else
        {
            transform.rotation = targetRotation;
        }
    }
}
